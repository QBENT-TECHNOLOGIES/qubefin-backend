using QubeFin.Loan.Persistence.Repositories;

namespace QubeFin.Loan.Application.LoanProducts.Models;

public static class LoanCreditAssessmentDefaults
{
    public const decimal MaxOutstandingLimit = 200000m;

    public static LoanCreditAssessmentData Create() => new(AssessmentParameters(), ScoreParameters(), CeilingBands());

    private static List<AssessmentParameterRow> AssessmentParameters()
    {
        (string Code, string Name, string Requirement)[] rows =
        [
            ("HOUSEHOLD_INCOME", "Household income", "R"),
            ("HOUSEHOLD_EXPENDITURE", "Household expenditure", "R"),
            ("BUSINESS_INCOME", "Business income", "O"),
            ("BUSINESS_EXPENDITURE", "Business expenditure", "O"),
            ("EXISTING_LOAN_OBLIGATIONS", "Existing loan obligations", "R"),
            ("FOIR_CALCULATION", "FOIR calculation", "R"),
            ("BUSINESS_CASH_FLOW", "Business cash flow", "O"),
            ("BANK_STATEMENT_ANALYSIS", "Bank statement analysis", "N"),
            ("BUSINESS_VINTAGE", "Business vintage", "O"),
            ("BUSINESS_STOCK", "Business stock", "N"),
            ("FIELD_VERIFICATION", "Field verification", "R"),
        ];

        return rows.Select((r, i) => new AssessmentParameterRow(r.Code, r.Name, r.Requirement, i + 1)).ToList();
    }

    private static ScoreBandRow Range(string label, decimal? min, decimal? max, int points) => new(label, min, max, points);
    private static ScoreBandRow Choice(string label, int points) => new(label, null, null, points);

    private static List<ScoreParameterRow> ScoreParameters()
    {
        var list = new List<ScoreParameterRow>();
        void Add(int group, string code, string name, string inputType, params ScoreBandRow[] bands) =>
            list.Add(new ScoreParameterRow(group, code, name, inputType, list.Count + 1, bands));

        Add(1, "EARNING_MEMBERS", "Number of earning members", "Number",
            Range("1", 1, 1, 1), Range("2", 2, 2, 3), Range("3", 3, 3, 4), Range("4 or more", 4, null, 5));
        Add(1, "NON_EARNING_MEMBERS", "Number of non-earning members", "Number",
            Range("2", 2, 2, 3), Range("4", 4, 4, 1), Range("5 or more", 5, null, 0));
        Add(1, "MULTIPLE_INCOME_SOURCES", "Multiple income sources", "Number",
            Range("1", 1, 1, 1), Range("2", 2, 2, 3), Range("3", 3, 3, 4), Range("4 or more", 4, null, 5));
        Add(1, "DEPENDENT_CHILDREN", "Dependent children", "Number",
            Range("0", 0, 0, 3), Range("1", 1, 1, 2), Range("2", 2, 2, 1), Range("3 or more", 3, null, 0));
        Add(1, "CASH_INFLOW_REGULARITY", "Regularity of cash inflow", "Option",
            Choice("Regular", 3), Choice("Seasonal", 1));
        Add(1, "PROJECT_VIABILITY", "Viability of the project", "Option",
            Choice("High", 4), Choice("Medium", 2), Choice("Low", 1));
        Add(1, "PROJECT_MANAGED_BY", "Project managed by", "Option",
            Choice("Own", 2), Choice("Other", 1));

        Add(2, "LOANS_PAST_YEAR", "Loans outstanding in the past year", "Number",
            Range("2 or less", null, 2, 5), Range("3", 3, 3, 3), Range("More than 3", 4, null, 0));
        Add(2, "NPA_LATE_REPAYMENT", "NPA or late repayment (credit bureau data)", "Option",
            Choice("No NPA", 5), Choice("Less than 2 late repayments", 3), Choice("More than 2", 0));
        Add(2, "CLIENT_VINTAGE", "Client vintage (cycles)", "Number",
            Range("More than 5", 6, null, 5), Range("4", 4, 4, 4), Range("3", 3, 3, 3),
            Range("2", 2, 2, 2), Range("Less than 2", null, 1, 1));
        Add(2, "PEER_RATING", "Peer rating by other members or persons", "Option",
            Choice("Good", 5), Choice("Medium", 3), Choice("Average", 2));

        Add(3, "HOUSEHOLD_CONDITION", "Household condition", "Option",
            Choice("Manageable households", 5), Choice("Low income households", 3));

        return list;
    }

    private static List<CeilingBandRow> CeilingBands() =>
    [
        new("A", "Low risk", 45, 50, 600, null, "Proceeds", 50m, MaxOutstandingLimit, 100000m, 1),
        new("B", "Moderate risk", 40, 44, 550, 599, "Normal review", 45m, MaxOutstandingLimit, 80000m, 2),
        new("C", "High risk", 35, 39, 500, 549, "Mid-level authority", 40m, MaxOutstandingLimit, 60000m, 3),
        new("D", "High risk", 30, 34, 400, 499, "Senior authority", 35m, MaxOutstandingLimit, 50000m, 4),
        new("E", "Extremely high risk", 0, 29, 0, 399, "Reject", null, MaxOutstandingLimit, null, 5),
    ];
}
