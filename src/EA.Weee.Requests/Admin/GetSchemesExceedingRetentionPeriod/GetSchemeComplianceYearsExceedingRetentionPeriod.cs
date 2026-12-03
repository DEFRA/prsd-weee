namespace EA.Weee.Requests
{
    using System.Collections.Generic;
    using Prsd.Core.Mediator;

    public class GetSchemeComplianceYearsExceedingRetentionPeriod : IRequest<List<int>>
    {
        public int RetentionPeriod { get; set; }

        public GetSchemeComplianceYearsExceedingRetentionPeriod(int retentionPeriod)
        {
            RetentionPeriod = retentionPeriod;
        }
    }
}
