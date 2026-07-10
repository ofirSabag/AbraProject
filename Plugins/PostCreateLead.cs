using Microsoft.Xrm.Sdk;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Plugins
{
    public class PostCreateLead : IPlugin
    {
        public void Execute(IServiceProvider serviceProvider)
        {
            var context = (IPluginExecutionContext)serviceProvider.GetService(typeof(IPluginExecutionContext));

            var tracingService = (ITracingService)serviceProvider.GetService(typeof(ITracingService));

            var serviceFactory = (IOrganizationServiceFactory)serviceProvider.GetService(typeof(IOrganizationServiceFactory));

            var service = serviceFactory.CreateOrganizationService(context.UserId);

            if (context.MessageName != "Create")
            {
                return;
            }

            if (!context.InputParameters.Contains("Target") || !(context.InputParameters["Target"] is Entity lead))
            {
                return;
            }
            try
            {
                tracingService.Trace(
                $"PostCreateLead started for Lead {lead.Id}");

                var email = lead.GetAttributeValue<string>("emailaddress1").Trim();
                if (string.IsNullOrEmpty(email))
                {
                    tracingService.Trace("no email was found for this lead");
                    return;
                }

                var contact = Queries.GetFirstByEmail(service, email);

                Guid contactId;
                if (contact != null)
                {
                    tracingService.Trace($"contact was found with id {contact.Id}");
                    contactId = contact.Id;
                }
                else
                {
                    tracingService.Trace("no contact was found, creating new contact");
                    var newContact = new Entity("contact");
                    newContact["emailaddress1"] = email;
                    var firstName = lead.GetAttributeValue<string>("firstname");
                    var lastName = lead.GetAttributeValue<string>("lastname");

                    if (!string.IsNullOrWhiteSpace(firstName))
                    {
                        newContact["firstname"] = firstName.Trim();
                    }

                    if (!string.IsNullOrWhiteSpace(lastName))
                    {
                        newContact["lastname"] = lastName.Trim();
                    }

                    contactId = service.Create(newContact);
                    tracingService.Trace($"new contact was created with id {contactId}");
                }

                var leadToUpdate = new Entity("lead", lead.Id);
                leadToUpdate["parentcontactid"] = new EntityReference("contact", contactId);
                service.Update(leadToUpdate);
                tracingService.Trace($"lead {lead.Id} linked to contact {contactId}");
            }
            catch (Exception ex) 
            {
                tracingService.Trace($"PostCreateLead failed: {ex.ToString()}");

                throw new InvalidPluginExecutionException(
                    "An error occurred while linking the Lead to a Contact.",
                    ex);
            }            
        }
    }
}
