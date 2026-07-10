using Microsoft.Xrm.Sdk;
using Microsoft.Xrm.Sdk.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins
{
    internal static class Queries
    {
        public static Entity GetFirstByEmail(IOrganizationService service,string email)
        {
            var query = new QueryExpression("contact")
            {
                ColumnSet = new ColumnSet(false),
                TopCount = 1
            };

            query.Criteria.AddCondition(
                "emailaddress1",
                ConditionOperator.Equal,
                email);
            query.AddOrder("createdon", OrderType.Ascending);

            return service
                .RetrieveMultiple(query)
                .Entities
                .FirstOrDefault();
        }
    }
}
