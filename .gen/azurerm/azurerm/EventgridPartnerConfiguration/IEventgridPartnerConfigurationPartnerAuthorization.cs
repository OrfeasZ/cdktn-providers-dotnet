using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.EventgridPartnerConfiguration
{
    [JsiiInterface(nativeType: typeof(IEventgridPartnerConfigurationPartnerAuthorization), fullyQualifiedName: "azurerm.eventgridPartnerConfiguration.EventgridPartnerConfigurationPartnerAuthorization")]
    public interface IEventgridPartnerConfigurationPartnerAuthorization
    {
        /// <summary>Expiration time of the partner authorization.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#authorization_expiration_time_in_utc EventgridPartnerConfiguration#authorization_expiration_time_in_utc}
        /// </remarks>
        [JsiiProperty(name: "authorizationExpirationTimeInUtc", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AuthorizationExpirationTimeInUtc
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of a verified partner.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_name EventgridPartnerConfiguration#partner_name}
        /// </remarks>
        [JsiiProperty(name: "partnerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PartnerName
        {
            get
            {
                return null;
            }
        }

        /// <summary>The immutable ID of the corresponding partner registration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_registration_id EventgridPartnerConfiguration#partner_registration_id}
        /// </remarks>
        [JsiiProperty(name: "partnerRegistrationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PartnerRegistrationId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IEventgridPartnerConfigurationPartnerAuthorization), fullyQualifiedName: "azurerm.eventgridPartnerConfiguration.EventgridPartnerConfigurationPartnerAuthorization")]
        internal sealed class _Proxy : DeputyBase, azurerm.EventgridPartnerConfiguration.IEventgridPartnerConfigurationPartnerAuthorization
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Expiration time of the partner authorization.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#authorization_expiration_time_in_utc EventgridPartnerConfiguration#authorization_expiration_time_in_utc}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "authorizationExpirationTimeInUtc", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AuthorizationExpirationTimeInUtc
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The name of a verified partner.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_name EventgridPartnerConfiguration#partner_name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "partnerName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PartnerName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The immutable ID of the corresponding partner registration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_partner_configuration#partner_registration_id EventgridPartnerConfiguration#partner_registration_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "partnerRegistrationId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PartnerRegistrationId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
