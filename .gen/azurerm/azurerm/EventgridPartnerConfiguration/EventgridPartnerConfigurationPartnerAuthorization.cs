using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.EventgridPartnerConfiguration
{
    [JsiiByValue(fqn: "azurerm.eventgridPartnerConfiguration.EventgridPartnerConfigurationPartnerAuthorization")]
    public class EventgridPartnerConfigurationPartnerAuthorization : azurerm.EventgridPartnerConfiguration.IEventgridPartnerConfigurationPartnerAuthorization
    {
        /// <summary>Expiration time of the partner authorization.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#authorization_expiration_time_in_utc EventgridPartnerConfiguration#authorization_expiration_time_in_utc}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "authorizationExpirationTimeInUtc", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AuthorizationExpirationTimeInUtc
        {
            get;
            set;
        }

        /// <summary>The name of a verified partner.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_name EventgridPartnerConfiguration#partner_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "partnerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PartnerName
        {
            get;
            set;
        }

        /// <summary>The immutable ID of the corresponding partner registration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_registration_id EventgridPartnerConfiguration#partner_registration_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "partnerRegistrationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PartnerRegistrationId
        {
            get;
            set;
        }
    }
}
