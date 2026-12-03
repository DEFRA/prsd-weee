namespace EA.Weee.RequestHandlers.Admin.GetSchemesExceedingRetentionPeriod
{
    using EA.Weee.Requests;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public interface IGetSchemeComplianceYearsExceedingRetentionPeriodDataAccess
    {
        Task<List<int>> GetItemsAsync(GetSchemeComplianceYearsExceedingRetentionPeriod request);
    }
}
