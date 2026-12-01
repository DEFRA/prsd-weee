namespace EA.Weee.RequestHandlers.Admin.RemoveAATFOrAeRecords
{
    using Domain.AatfReturn;
    using EA.Weee.Core.Admin;
    using EA.Weee.DataAccess;
    using System;
    using System.Collections.Generic;
    using System.Data.Entity;
    using System.Linq;
    using System.Threading.Tasks;

    internal class GetAatfOrAeRetentionPeriodDataAccess : IGetAatfOrAeRetentionPeriodDataAccess
    {
        private readonly WeeeContext context;
        public GetAatfOrAeRetentionPeriodDataAccess(WeeeContext context)
        {
            this.context = context;
        }

        public async Task<List<Aatf>> GetFilteredAatfs(RemoveAatfOrAeFilter filter)
        {
            var userCompetentAuthority = context.CompetentAuthorityUsers.SingleOrDefault(x => x.UserId == filter.UserId);

            if (userCompetentAuthority == null)
            {
                return new List<Aatf>();
            }

            var facilityTypeVal = filter.FacilityType == Core.AatfReturn.FacilityType.Aatf ? 1 : 2;

            var query = context.Aatfs.Where(x => x.CompetentAuthority.Id == userCompetentAuthority.CompetentAuthorityId &&
                                                 x.FacilityType.Value == facilityTypeVal);

            if (!string.IsNullOrWhiteSpace(filter.Name))
            {
                var name = filter.Name.ToLower();

                query = query.Where(x => x.Name.ToLower().Contains(name));
            }

            if (!string.IsNullOrWhiteSpace(filter.ApprovalNumber))
            {
                var approvalNumber = filter.ApprovalNumber.ToLower();

                query = query.Where(x => x.ApprovalNumber.ToLower().Contains(approvalNumber));
            }

            if (filter.ComplianceYear.HasValue)
            {
                // Specific compliance year requested
                query = query.Where(x => x.ComplianceYear == filter.ComplianceYear.Value);
            }
            else
            {
                // No year supplied - show current year and previous 6 years
                var retenctionPeriodYear = DateTime.UtcNow.Year - filter.RetenctionPeriod;

                query = query.Where(x => x.ComplianceYear <= retenctionPeriodYear);

                //var currentYear = DateTime.UtcNow.Year;
                //var startYear = currentYear - filter.RetenctionPeriod;

                //query = query.Where(x => x.ComplianceYear >= startYear &&
                //                         x.ComplianceYear <= currentYear);
            }

            if (filter.SelectedStatus.HasValue)
            {
                query = query.Where(x => x.AatfStatus.Value == filter.SelectedStatus.Value);
            }

            var aatfList = await query.OrderBy(x => x.ComplianceYear)
                                      .ThenBy(x => x.Name)
                                      .ToListAsync();

            return aatfList;
        }
    }
}
