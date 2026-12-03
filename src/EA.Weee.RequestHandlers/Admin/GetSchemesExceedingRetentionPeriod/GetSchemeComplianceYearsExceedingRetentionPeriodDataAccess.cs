namespace EA.Weee.RequestHandlers.Admin.GetSchemesExceedingRetentionPeriod
{
    using EA.Weee.DataAccess;
    using EA.Weee.Requests;
    using System.Collections.Generic;
    using System.Threading.Tasks;

    public class GetSchemeComplianceYearsExceedingRetentionPeriodDataAccess : IGetSchemeComplianceYearsExceedingRetentionPeriodDataAccess
    {
        private readonly WeeeContext context;

        public GetSchemeComplianceYearsExceedingRetentionPeriodDataAccess(WeeeContext context)
        {
            this.context = context;
        }

        public async Task<List<int>> GetItemsAsync(GetSchemeComplianceYearsExceedingRetentionPeriod request)
        {
            return await context.StoredProcedures.SpgSchemeComplianceYearsExceedingRetentionPeriod(request.RetentionPeriod);
        }
    }
}
