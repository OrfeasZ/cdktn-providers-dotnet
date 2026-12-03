using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AppServiceConnection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.appServiceConnection.AppServiceConnectionAuthentication")]
    public class AppServiceConnectionAuthentication : azurerm.AppServiceConnection.IAppServiceConnectionAuthentication
    {
        /// <summary>The authentication type.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#type AppServiceConnection#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }

        /// <summary>Service Principal certificate for `servicePrincipal` auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#certificate AppServiceConnection#certificate}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "certificate", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Certificate
        {
            get;
            set;
        }

        /// <summary>Client ID for `userAssignedIdentity` or `servicePrincipal` auth.</summary>
        /// <remarks>
        /// When <c>type</c> is set to <c>userAssignedIdentity</c>, <c>client_id</c> and <c>subscription_id</c> should be either both specified or both not specified.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#client_id AppServiceConnection#client_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "clientId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ClientId
        {
            get;
            set;
        }

        /// <summary>Username or account name for secret auth.</summary>
        /// <remarks>
        /// <c>name</c> and <c>secret</c> should be either both specified or both not specified when <c>type</c> is set to <c>secret</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#name AppServiceConnection#name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Name
        {
            get;
            set;
        }

        /// <summary>Principal ID for `servicePrincipal` auth.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#principal_id AppServiceConnection#principal_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "principalId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrincipalId
        {
            get;
            set;
        }

        /// <summary>Password or account key for secret auth.</summary>
        /// <remarks>
        /// <c>secret</c> and <c>name</c> should be either both specified or both not specified when <c>type</c> is set to <c>secret</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#secret AppServiceConnection#secret}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "secret", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Secret
        {
            get;
            set;
        }

        /// <summary>Subscription ID for `userAssignedIdentity`. `subscription_id` and `client_id` should be either both specified or both not specified.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/app_service_connection#subscription_id AppServiceConnection#subscription_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subscriptionId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SubscriptionId
        {
            get;
            set;
        }
    }
}
