using QubeFin.Hrms.Application.Employees.Queries;
using QubeFin.Persistence.Models.Hrms;

namespace QubeFin.Hrms.Application.Employees.Services;

/// <summary>
/// Company-wise reporting tree: MD > department HODs > staff. The department that runs the field offices (Operations)
/// continues with its Vice President, then down the organization units: DM > AM > BM + ABM > Credit Officers.
/// Only the requested employee's superiors and team are returned.
/// </summary>
public static class EmployeeHierarchyBuilder
{
    private const string ManagingDirector = "Managing Director";
    private const string VicePresident = "Vice President";
    private static readonly string[] UnitHeadPosts = ["Divisional Manager", "Area Manager", "Branch Manager", "Assistant Branch Manager"];
    private static readonly Guid RootKey = Guid.Empty;
    private const int MaxDepth = 50;

    private sealed record Node(List<EmployeePosition> Members, string SortName, bool IsGroup, string? Vacant = null)
    {
        public List<string> Departments { get; } = [];   // headed by this card's HOD
        public string? OfficeOf { get; init; }           // department this card stands for, when its HOD is the MD
    }

    // Null when the employee has no current designation
    public static EmployeeHierarchyResponse? Build(EmployeeHierarchySource source, Guid employeeId)
    {
        var everyone = source.Positions
            .GroupBy(p => p.EmployeeId)
            .Select(g => g.OrderByDescending(p => p.EffectiveFrom).First())
            .ToDictionary(p => p.EmployeeId);

        if (!everyone.TryGetValue(employeeId, out var self)) return null;

        var company = everyone.Values.Where(p => p.CompanyId == self.CompanyId).ToList();
        var units = source.Units.ToDictionary(u => u.Id);

        // Head Office is the top unit, every unit below it is a field office
        bool IsField(Guid unitId) => units.TryGetValue(unitId, out var unit) && unit.ParentId is not null;

        // Heads are the company's own; when it has none, the other company's head who actually runs it is shown
        List<EmployeePosition> OwnOrOther(IEnumerable<EmployeePosition> candidates)
        {
            var all = candidates.OrderBy(p => p.EffectiveFrom).ThenBy(p => p.Name).ToList();
            var own = all.Where(p => p.CompanyId == self.CompanyId).ToList();
            return own.Count > 0 ? own : all;
        }

        var nodes = new Dictionary<Guid, Node>();
        var reportsTo = new Dictionary<Guid, Guid?>();
        var placed = new Dictionary<Guid, Guid>();   // MD and HODs -> their node

        #region MD
        var directors = OwnOrOther(everyone.Values.Where(p => p.Post == ManagingDirector));
        nodes[RootKey] = new Node(directors, ManagingDirector, true, directors.Count == 0 ? ManagingDirector : null);
        reportsTo[RootKey] = null;
        foreach (var director in directors) placed[director.EmployeeId] = RootKey;
        #endregion

        #region Department HODs
        // The field offices belong to the department most of their heads are in (Operations)
        var fieldDepartmentId = company
            .Where(p => p.DepartmentId is not null && IsField(p.OrganizationUnitId))
            .GroupBy(p => p.DepartmentId)
            .OrderByDescending(g => g.Count(p => UnitHeadPosts.Contains(p.Post)))
            .ThenByDescending(g => g.Count())
            .Select(g => g.Key)
            .FirstOrDefault();

        var companyIds = company.Select(p => p.EmployeeId).ToHashSet();
        var staffedDepartmentIds = company
            .Where(p => p.DepartmentId is not null && !placed.ContainsKey(p.EmployeeId))
            .Select(p => p.DepartmentId!.Value)
            .ToHashSet();

        var departmentNodes = new Dictionary<Guid, Guid>();
        foreach (var department in source.Departments.OrderBy(d => d.Name))
        {
            var hod = department.HodEmployeeId is Guid hodId ? everyone.GetValueOrDefault(hodId) : null;
            if (!staffedDepartmentIds.Contains(department.Id) && (hod is null || !companyIds.Contains(hod.EmployeeId))) continue;

            if (hod is null)
            {
                nodes[department.Id] = new Node([], department.Name, true, $"{department.Name} Department");
                reportsTo[department.Id] = RootKey;
                departmentNodes[department.Id] = department.Id;
                continue;
            }

            // The MD, or a HOD of several departments, keeps a single card
            if (!placed.TryGetValue(hod.EmployeeId, out var key))
            {
                key = placed[hod.EmployeeId] = hod.EmployeeId;
                nodes[key] = new Node([hod], department.Name, true);
                reportsTo[key] = RootKey;
            }
            nodes[key].Departments.Add(department.Name.Trim());
            departmentNodes[department.Id] = key;
        }

        Guid DepartmentNode(Guid? departmentId) =>
            departmentId is Guid id ? departmentNodes.GetValueOrDefault(id, RootKey) : RootKey;
        #endregion

        #region Head Office of the field department
        var fieldParentKey = DepartmentNode(fieldDepartmentId);
        if (fieldDepartmentId is Guid fieldId)
        {
            // Under the MD the department gets a card of its own; otherwise its HOD's card is used
            if (fieldParentKey == RootKey)
            {
                var name = source.Departments.First(d => d.Id == fieldId).Name.Trim();
                fieldParentKey = Guid.NewGuid();
                nodes[fieldParentKey] = new Node([], name, true) { OfficeOf = name };
                reportsTo[fieldParentKey] = RootKey;
            }

            // The Incharge leads the DMs; without one, the Vice President. Everyone else shares a card beside them.
            var office = everyone.Values
                .Where(p => p.DepartmentId == fieldId && !IsField(p.OrganizationUnitId) && !placed.ContainsKey(p.EmployeeId))
                .ToList();
            var leads = OwnOrOther(office.Any(p => p.IsIncharge) ? office.Where(p => p.IsIncharge) : office.Where(p => p.Post == VicePresident));
            var others = office.Where(p => p.CompanyId == self.CompanyId && !leads.Contains(p)).OrderBy(p => p.Name).ToList();

            Guid AddOfficeCard(List<EmployeePosition> members, bool isGroup)
            {
                var key = Guid.NewGuid();
                nodes[key] = new Node(members, members[0].Name, isGroup);
                reportsTo[key] = fieldParentKey;
                foreach (var p in members) placed[p.EmployeeId] = key;
                return key;
            }
            if (others.Count > 0) AddOfficeCard(others, false);
            if (leads.Count > 0) fieldParentKey = AddOfficeCard(leads, true);
        }
        #endregion

        #region Field offices
        // Head of a unit is its Incharge; without one, its head posts share the card (BM + ABM, two DMs ...)
        var unitHeads = everyone.Values
            .Where(p => IsField(p.OrganizationUnitId))
            .GroupBy(p => p.OrganizationUnitId)
            .ToDictionary(g => g.Key, g => g.Any(p => p.IsIncharge)
                ? g.Where(p => p.IsIncharge).OrderBy(p => p.EffectiveFrom).Take(1).ToList()
                : OwnOrOther(g.Where(p => UnitHeadPosts.Contains(p.Post))));

        bool IsHead(EmployeePosition p) =>
            unitHeads.TryGetValue(p.OrganizationUnitId, out var heads) && heads.Any(h => h.EmployeeId == p.EmployeeId);

        var staff = company.Where(p => !placed.ContainsKey(p.EmployeeId)).ToList();
        var fieldStaff = staff
            .Where(p => IsField(p.OrganizationUnitId) && (p.DepartmentId is null || p.DepartmentId == fieldDepartmentId || IsHead(p)))
            .ToList();

        // Every unit with staff in or below it gets a card, so a unit without a head shows as vacant
        var unitNodes = new Dictionary<Guid, Guid>();
        foreach (var p in fieldStaff)
        {
            for (var id = p.OrganizationUnitId; IsField(id) && !unitNodes.ContainsKey(id); id = units[id].ParentId!.Value)
            {
                var heads = unitHeads.GetValueOrDefault(id, []);
                var free = heads.Where(h => !placed.ContainsKey(h.EmployeeId)).ToList();

                // A unit run by the MD or a HOD continues from the card they already have
                if (heads.Count > 0 && free.Count == 0)
                {
                    unitNodes[id] = placed[heads[0].EmployeeId];
                    continue;
                }
                unitNodes[id] = id;
                nodes[id] = new Node(free, units[id].Name, true, free.Count == 0 ? units[id].Name : null);
            }
        }
        foreach (var (unitId, key) in unitNodes)
        {
            if (unitId != key) continue;
            reportsTo[key] = unitNodes.TryGetValue(units[unitId].ParentId!.Value, out var parentKey) ? parentKey : fieldParentKey;
        }
        #endregion

        #region Staff
        var fieldStaffIds = fieldStaff.Select(p => p.EmployeeId).ToHashSet();
        foreach (var p in staff)
        {
            var isFieldStaff = fieldStaffIds.Contains(p.EmployeeId);
            if (isFieldStaff && IsHead(p)) continue;
            nodes[p.EmployeeId] = new Node([p], p.Name, false);
            reportsTo[p.EmployeeId] = isFieldStaff ? unitNodes[p.OrganizationUnitId] : DepartmentNode(p.DepartmentId);
        }
        #endregion

        #region Superiors and team of the employee
        var subordinates = reportsTo.Where(r => r.Value is not null).ToLookup(r => r.Value!.Value, r => r.Key);

        EmployeeHierarchyMember ToMember(EmployeePosition m) => new(m.EmployeeId, m.Code, m.Name, m.OrganizationUnit, m.Designation);

        EmployeeHierarchyNode ToResponse(Guid key, List<EmployeeHierarchyNode> children)
        {
            var node = nodes[key];
            return new EmployeeHierarchyNode(
                node.Members.Select(ToMember).ToList(),
                children,
                node.Vacant,
                node.Departments.Count > 0 ? $"HOD | {string.Join(", ", node.Departments)}" : node.OfficeOf is null ? null : $"{node.OfficeOf} Department");
        }

        var visited = new HashSet<Guid>();   // guards against a loop in the unit parents
        EmployeeHierarchyNode BuildTeam(Guid key) => ToResponse(key, subordinates[key]
            .Where(visited.Add)
            .OrderByDescending(k => nodes[k].IsGroup)
            .ThenBy(k => nodes[k].SortName)
            .Select(BuildTeam)
            .ToList());

        var current = placed.TryGetValue(self.EmployeeId, out var placedKey) ? placedKey
            : nodes.ContainsKey(self.EmployeeId) ? self.EmployeeId
            : self.OrganizationUnitId;
        var tree = BuildTeam(current);

        // The same team department-wise, in chart order (heads before their staff)
        IEnumerable<EmployeeHierarchyMember> Team(EmployeeHierarchyNode node) => node.Members.Concat(node.Children.SelectMany(Team));
        var departmentsById = source.Departments.ToDictionary(d => d.Id);
        var departments = Team(tree)
            .GroupBy(m => everyone[m.Id].DepartmentId is Guid id ? departmentsById.GetValueOrDefault(id) : null)
            .Select(g =>
            {
                var hod = g.Key?.HodEmployeeId is Guid hodId ? everyone.GetValueOrDefault(hodId) : null;
                return new EmployeeHierarchyDepartment(g.Key?.Name, hod is null ? null : ToMember(hod), g.Where(m => m.Id != hod?.EmployeeId).ToList());
            })
            .OrderBy(d => d.Name is null)
            .ThenBy(d => d.Name)
            .ToList();

        for (var depth = 0; reportsTo[current] is Guid parent && depth < MaxDepth; depth++)
        {
            tree = ToResponse(parent, [tree]);
            current = parent;
        }
        #endregion

        return new EmployeeHierarchyResponse(self.EmployeeId, tree, departments);
    }
}
