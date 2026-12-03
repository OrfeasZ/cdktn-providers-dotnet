using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayHttpListenerCustomErrorConfiguration), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayHttpListenerCustomErrorConfiguration")]
    public interface IApplicationGatewayHttpListenerCustomErrorConfiguration
    {
        /// <summary>Error page URL of the Application Gateway custom error.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#custom_error_page_url ApplicationGateway#custom_error_page_url}
        /// </remarks>
        [JsiiProperty(name: "customErrorPageUrl", typeJson: "{\"primitive\":\"string\"}")]
        string CustomErrorPageUrl
        {
            get;
        }

        /// <summary>Status code of the Application Gateway custom error.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#status_code ApplicationGateway#status_code}
        /// </remarks>
        [JsiiProperty(name: "statusCode", typeJson: "{\"primitive\":\"string\"}")]
        string StatusCode
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayHttpListenerCustomErrorConfiguration), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayHttpListenerCustomErrorConfiguration")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayHttpListenerCustomErrorConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Error page URL of the Application Gateway custom error.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#custom_error_page_url ApplicationGateway#custom_error_page_url}
            /// </remarks>
            [JsiiProperty(name: "customErrorPageUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string CustomErrorPageUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Status code of the Application Gateway custom error.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#status_code ApplicationGateway#status_code}
            /// </remarks>
            [JsiiProperty(name: "statusCode", typeJson: "{\"primitive\":\"string\"}")]
            public string StatusCode
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
