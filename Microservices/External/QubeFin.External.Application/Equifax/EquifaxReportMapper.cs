using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;
using QubeFin.Persistence.Entities;

namespace QubeFin.External.Application.Equifax;

public record MappedReport(TblCreditBureauReport Report, byte[]? Pdf);

// Turns the Equifax cir360Report JSON into the credit bureau report tables. Equifax sends everything as text, with stray
// spaces and quotes, "*" for blank and keys that sometimes have a leading space, so every read goes through the helpers below.
// The enquiry list is not stored (there is no table for it).
public static partial class EquifaxReportMapper
{
    [GeneratedRegex(@"\d{2}-\d{2}-\d{4}")] private static partial Regex DateInText();

    private static readonly string[] DateFormats = ["yyyy-MM-dd", "dd-MM-yyyy", "yyyy-MM-ddTHH:mm:ss", "dd/MM/yyyy"];

    // The (list name in the response, identity type stored) pairs
    private static readonly (string Key, string Type)[] IdentityLists =
    [
        ("PANId", "PAN"), ("VoterID", "Voter ID"), ("NationalIDCard", "National ID"), ("RationCard", "Ration Card"),
        ("PassportId", "Passport"), ("DriverLicense", "Driving Licence"), ("OtherId", "Other")
    ];

    // null when the response holds no credit record (no hit)
    public static MappedReport? Map(string body, Guid creditOrganizationId, Guid memberId, Guid userId)
    {
        using var doc = JsonDocument.Parse(body);
        var root = doc.RootElement;
        var item = Arr(root.Get("CCRResponse").Get("CIRReportDataLst")).FirstOrDefault();
        var data = Arr(item.Get("ReportData")).FirstOrDefault();
        if (data.ValueKind != JsonValueKind.Object) return null;

        var report = new TblCreditBureauReport
        {
            Id = Guid.NewGuid(),
            MemberId = memberId,
            CreditOrganizationId = creditOrganizationId,
            ReportOrderNumber = Str(item.Get("InquiryResponseHeader").Get("ReportOrderNO")) ?? Str(root.Get("InquiryResponseHeader").Get("ReportOrderNO")),
            CreatedBy = userId,
            CreatedOn = DateTime.Now
        };

        var personal = data.Get("IDAndContactInfo").Get("PersonalInfo");
        report.ConsumerFullName = Str(personal.Get("Name").Get("FullName"));
        report.AliasName = Str(personal.Get("AliasName").Get("Name")) ?? Str(personal.Get("AliasName"));
        report.DateOfBirth = Date(personal.Get("DateOfBirth"));
        report.Gender = Str(personal.Get("Gender"));
        report.AgeInYears = Int(personal.Get("Age").Get("Age"));
        report.Occupation = Str(personal.Get("Occupation"));
        report.MaritalStatus = Str(personal.Get("MaritalStatus"));
        report.MonthlyFamilyIncomeAmount = Dec(personal.Get("IncomeDetails").Get("monthlyFamilyIncome"));
        report.FamilyIncomeReportedDate = Date(personal.Get("IncomeDetails").Get("familyIncomeReportedDate"));

        // scores and the reasons behind them
        foreach (var score in Arr(data.Get("ScoreDetails")))
        {
            var type = Str(score.Get("Type"));
            if (string.Equals(type, "ERS", StringComparison.OrdinalIgnoreCase))
            {
                report.CreditScore = Int(score.Get("Value"));
                report.CreditScoreVersion = Str(score.Get("Version"));
            }
            else if (string.Equals(type, "MRS", StringComparison.OrdinalIgnoreCase))
            {
                report.MicrofinanceScore = Int(score.Get("Value"));
                report.MicrofinanceScoreVersion = Str(score.Get("Version"));
            }
            foreach (var element in Arr(score.Get("ScoringElements")))
                report.TblCreditBureauReportScoreFactors.Add(new TblCreditBureauReportScoreFactor
                {
                    Id = Guid.NewGuid(),
                    ScoreType = type ?? string.Empty,
                    SequenceNo = Int(element.Get("seq")),
                    FactorCode = Str(element.Get("code")),
                    FactorDescription = Str(element.Get("Description"))
                });
        }

        // totals for the whole report, then one summary row per segment
        var summary = data.Get("AccountSummary").Get("ConsolidateCreditSummary");
        var overall = summary.Get("OverAll");
        report.NoOfActiveAccounts = Int(overall.Get("NumberOfOpenAccounts"));
        report.NoOfPastDueAccounts = Int(overall.Get("NumberOfPastDueAccounts"));
        report.TotalOutstandingBalanceAmount = Dec(overall.Get("TotalOutstandingBalance"));
        report.TotalMonthlyInstallmentAmount = Dec(overall.Get("TotalInstallmentAmount"));
        report.NoOfDelinquentAccounts = Int(overall.Get("NoOfDelinquentAccounts"));
        report.TotalOutstandingDelinquentAmount = Dec(overall.Get("OutstandingDelinquentAccounts"));
        report.TotalOutstandingUnsecuredAmount = Dec(overall.Get("TotalOutstandingUnsecured"));

        foreach (var (segment, storedSegment) in new[] { ("Retail", "RETAIL"), ("Microfinance", "MFI") })   // the tables only allow RETAIL or MFI
        {
            var s = summary.Get(segment);
            if (s.ValueKind != JsonValueKind.Object) continue;
            report.TblCreditBureauReportSummaries.Add(new TblCreditBureauReportSummary
            {
                Id = Guid.NewGuid(),
                AccountSegment = storedSegment,
                NoOfAccounts = Int(s.Get("NoOfAccounts")),
                NoOfActiveAccounts = Int(s.Get("NoOfActiveAccounts")),
                NoOfPastDueAccounts = Int(s.Get("NoOfPastDueAccounts")),
                NoOfDelinquentAccounts = Int(s.Get("NoOfDelinquentAccounts")),
                NoOfWrittenOffAccounts = Int(s.Get("NoOfWriteOffs")),
                NoOfZeroBalanceAccounts = Int(s.Get("NoOfZeroBalanceAccounts")),
                NoOfActiveLenders = Int(s.Get("NoOfActiveLenders")),
                NoOfDelinquentAccountsExceedingLimit = Int(s.Get("NoOfDelinquentAccountsExceedingOutstandingLimit")),
                NoOfLoansWithReportedEmi = Int(s.Get("NumberOfLoansWithReportedEMI")),
                TotalSanctionAmount = Dec(s.Get("TotalSanctionAmount")),
                TotalHighCreditAmount = Dec(s.Get("TotalHighCredit")),
                TotalCreditLimitAmount = Dec(s.Get("TotalCreditLimit")),
                TotalOutstandingBalanceAmount = Dec(s.Get("TotalBalanceAmount")),
                TotalPastDueAmount = Dec(s.Get("TotalPastDue")),
                TotalMonthlyPaymentAmount = Dec(s.Get("TotalMonthlyPaymentAmount")),
                TotalWrittenOffAmount = Dec(s.Get("TotalWrittenOffAmount")),
                TotalOutstandingDelinquentAmount = Dec(s.Get("TotalOutstandingDelinquentAccounts")),
                TotalOutstandingUnsecuredAmount = Dec(s.Get("TotalOutstandingUnsecured")),
                AverageOpenBalanceAmount = Dec(s.Get("AverageOpenBalance")),
                SingleHighestCreditAmount = Dec(s.Get("SingleHighestCredit")),
                SingleHighestSanctionAmount = Dec(s.Get("SingleHighestSanctionAmount")),
                SingleHighestBalanceAmount = Dec(s.Get("SingleHighestBalance")),
                MaxDaysPastDue = Int(s.Get("MaxDaysPastDue")),
                RecentAccountDate = DateInTextValue(s.Get("RecentAccount")),
                OldestAccountDate = DateInTextValue(s.Get("OldestAccount"))
            });
        }

        // accounts
        var accounts = data.Get("Accounts");
        foreach (var a in Arr(accounts.Get("RetailAccountDetails")))
        {
            var account = new TblCreditBureauReportAccount
            {
                Id = Guid.NewGuid(),
                AccountSegment = "RETAIL",
                SequenceNo = Int(a.Get("seq")),
                Institution = Str(a.Get("Institution")),
                AccountNumber = Str(a.Get("AccountNumber")),
                AccountType = Str(a.Get("AccountType")),
                OwnershipType = Str(a.Get("OwnershipType")),
                CurrentBalanceAmount = Dec(a.Get("Balance")),
                IsAccountOpen = OpenFlag(a.Get("Open")),
                SanctionAmount = Dec(a.Get("SanctionAmount")),
                ReportedDate = Date(a.Get("DateReported")),
                AccountOpenedDate = Date(a.Get("DateOpened")),
                AccountClosedDate = Date(a.Get("DateClosed")),
                ClosureReason = Str(a.Get("Reason")),
                InterestRatePercent = Dec(a.Get("InterestRate")),
                RepaymentTenureMonths = Int(a.Get("RepaymentTenure")),
                InstallmentAmount = Dec(a.Get("InstallmentAmount")),
                RepaymentFrequency = Str(a.Get("TermFrequency")),
                CreditLimitAmount = Dec(a.Get("CreditLimit")),
                AccountStatus = Str(a.Get("AccountStatus")),
                AssetClassification = Str(a.Get("AssetClassification")),
                DaysPastDue = Int(a.Get("DaysPastDue")),
                DataSource = Str(a.Get("source")),
                LoanCategory = Str(a.Get("LoanCategoryType"))
            };
            foreach (var h in Arr(a.Get("History48Months")))
            {
                var month = HistoryMonth(h.Get("key"));
                if (month is null) continue;
                account.TblCreditBureauReportAccountHistories.Add(new TblCreditBureauReportAccountHistory
                {
                    Id = Guid.NewGuid(),
                    HistoryMonthDate = month.Value,
                    PaymentStatus = Str(h.Get("PaymentStatus")),
                    DaysPastDue = Int(h.Get("DaysPastDue")),
                    AssetClassificationStatus = Str(h.Get("AssetClassificationStatus")),
                    SuitFiledStatus = Str(h.Get("SuitFiledStatus"))
                });
            }
            report.TblCreditBureauReportAccounts.Add(account);
        }

        foreach (var a in Arr(accounts.Get("MicrofinanceAccountDetails")))
        {
            var more = a.Get("AdditionalMFIDetails");
            var keyPerson = a.Get("KeyPerson");
            var account = new TblCreditBureauReportAccount
            {
                Id = Guid.NewGuid(),
                AccountSegment = "MFI",
                SequenceNo = Int(a.Get("seq")),
                Institution = Str(a.Get("Institution")),
                InstitutionType = Str(a.Get("InstitutionType")),
                AccountNumber = Str(a.Get("AccountNumber")),
                CurrentBalanceAmount = Dec(a.Get("CurrentBalance")),
                PastDueAmount = Dec(a.Get("PastDueAmount")),
                DisbursedAmount = Dec(a.Get("DisbursedAmount")),
                LoanCategory = Str(a.Get("LoanCategory")) ?? Str(a.Get("LoanCategoryType")),
                LoanPurpose = Str(a.Get("LoanPurpose")),
                IsAccountOpen = OpenFlag(a.Get("Open")),
                SanctionAmount = Dec(a.Get("SanctionAmount")),
                LastPaymentDate = Date(a.Get("LastPaymentDate")),
                ReportedDate = Date(a.Get("DateReported")),
                AccountOpenedDate = Date(a.Get("DateOpened")),
                AccountClosedDate = Date(a.Get("DateClosed")),
                ClosureReason = Str(a.Get("Reason")),
                LoanCycleId = Str(a.Get("LoanCycleID")),
                SanctionedDate = Date(a.Get("DateSanctioned")),
                LoanApplicationDate = Date(a.Get("DateApplied")),
                LoanAppliedAmount = Dec(a.Get("AppliedAmount")),
                NoOfInstallments = Int(a.Get("NoOfInstallments")),
                RepaymentFrequency = Str(a.Get("RepaymentTenure")),
                InstallmentAmount = Dec(a.Get("InstallmentAmount")),
                KeyPersonName = Str(keyPerson.Get("Name")),
                KeyPersonRelation = Str(keyPerson.Get("RelationType")),
                KeyPersonAssociation = Str(keyPerson.Get("associationType")),
                AccountStatus = Str(a.Get("AccountStatus")),
                DaysPastDue = Int(a.Get("DaysPastDue")),
                MaxDaysPastDue = Int(a.Get("MaxDaysPastDue")),
                InsuranceType = Str(a.Get("TypeOfInsurance")),
                InsurancePolicyAmount = Dec(a.Get("InsurancePolicyAmount")),
                NoOfMeetingsMissed = Int(a.Get("NumberOfMeetingsMissed")),
                DataSource = Str(a.Get("source")),
                MfiBranchId = Str(a.Get("branchIDMFI")),
                MfiKendraId = Str(a.Get("kendraIDMFI")),
                MfiMemberId = Str(more.Get("MemberId")),
                MfiClientName = Str(more.Get("MFIClientFullname"))
            };
            foreach (var h in Arr(a.Get("History24Months")))
            {
                var month = HistoryMonth(h.Get("key"));
                if (month is null) continue;
                account.TblCreditBureauReportAccountHistories.Add(new TblCreditBureauReportAccountHistory
                {
                    Id = Guid.NewGuid(),
                    HistoryMonthDate = month.Value,
                    PaymentStatus = Str(h.Get("PaymentStatus")),
                    DaysPastDue = Int(h.Get("DaysPastDue"))
                });
            }
            report.TblCreditBureauReportAccounts.Add(account);
        }

        // contact details of the person
        var contact = data.Get("IDAndContactInfo");
        foreach (var (key, type) in IdentityLists)
            foreach (var i in Arr(contact.Get("IdentityInfo").Get(key)))
            {
                var number = Str(i.Get("IdNumber"));
                if (number is null) continue;
                report.TblCreditBureauReportIdentities.Add(new TblCreditBureauReportIdentity
                {
                    Id = Guid.NewGuid(),
                    IdentityType = type,
                    IdentityNumber = number,
                    ReportedDate = Date(i.Get("ReportedDate"))
                });
            }

        foreach (var a in Arr(contact.Get("AddressInfo")))
            report.TblCreditBureauReportAddresses.Add(new TblCreditBureauReportAddress
            {
                Id = Guid.NewGuid(),
                FullAddress = Str(a.Get("Address")),
                State = Str(a.Get("State")),
                PostalCode = Str(a.Get("Postal")),
                ReportedDate = Date(a.Get("ReportedDate"))
            });

        foreach (var p in Arr(contact.Get("PhoneInfo")))
            report.TblCreditBureauReportPhones.Add(new TblCreditBureauReportPhone
            {
                Id = Guid.NewGuid(),
                SequenceNo = Int(p.Get("seq")),
                PhoneType = Str(p.Get("typeCode")),
                PhoneNumber = Str(p.Get("Number")),
                ReportedDate = Date(p.Get("ReportedDate"))
            });

        foreach (var i in Arr(data.Get("IncomeDetails")))
        {
            var occupation = Str(i.Get("occupation"));
            var income = Dec(i.Get("monthlyIncome"));
            var expense = Dec(i.Get("monthlyExpense"));
            if (occupation is null && income is null && expense is null) continue;   // most rows are empty
            report.TblCreditBureauReportIncomes.Add(new TblCreditBureauReportIncome
            {
                Id = Guid.NewGuid(),
                Occupation = occupation,
                MonthlyIncomeAmount = income,
                MonthlyExpenseAmount = expense,
                ReportedDate = Date(i.Get("reportedDate"))
            });
        }

        byte[]? pdf = null;
        var encoded = Str(root.Get("EncodedPdf"));
        if (encoded is not null)
        {
            try { pdf = Convert.FromBase64String(encoded); }
            catch (FormatException) { }
        }
        return new MappedReport(report, pdf);
    }

    // ---- readers -------------------------------------------------------------------------------------------------

    // The property with this name (spaces around the name in the response are ignored). Undefined when it is not there,
    // so calls can be chained without checks.
    private static JsonElement Get(this JsonElement element, string name)
    {
        if (element.ValueKind != JsonValueKind.Object) return default;
        foreach (var property in element.EnumerateObject())
            if (string.Equals(property.Name.Trim(), name, StringComparison.OrdinalIgnoreCase)) return property.Value;
        return default;
    }

    private static IEnumerable<JsonElement> Arr(JsonElement element) =>
        element.ValueKind == JsonValueKind.Array ? element.EnumerateArray() : [];

    // Trimmed text without stray quotes; null for empty, "*" or an object/array
    private static string? Str(JsonElement element)
    {
        var text = element.ValueKind switch
        {
            JsonValueKind.String => element.GetString(),
            JsonValueKind.Number => element.GetRawText(),
            _ => null
        };
        text = text?.Replace("\"", "").Trim();
        return string.IsNullOrEmpty(text) || text == "*" ? null : text;
    }

    private static decimal? Dec(JsonElement element) =>
        decimal.TryParse(Str(element)?.Replace(",", ""), NumberStyles.Number, CultureInfo.InvariantCulture, out var value) ? value : null;

    private static int? Int(JsonElement element) => Dec(element) is { } d && d is >= int.MinValue and <= int.MaxValue ? (int)d : null;

    private static DateOnly? Date(JsonElement element) =>
        DateTime.TryParseExact(Str(element), DateFormats, CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? DateOnly.FromDateTime(value) : null;

    // "Personal Loan on 06-02-2017"
    private static DateOnly? DateInTextValue(JsonElement element)
    {
        var match = Str(element) is { } text ? DateInText().Match(text) : null;
        return match is { Success: true } && DateOnly.TryParseExact(match.Value, "dd-MM-yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? value : null;
    }

    // "03-25" (MM-yy) -> the first of that month
    private static DateOnly? HistoryMonth(JsonElement element) =>
        DateOnly.TryParseExact("01-" + Str(element), "dd-MM-yy", CultureInfo.InvariantCulture, DateTimeStyles.None, out var value) ? value : null;

    private static bool? OpenFlag(JsonElement element) => Str(element) is { } text ? string.Equals(text, "Yes", StringComparison.OrdinalIgnoreCase) : null;
}
