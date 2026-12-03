using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayProbeMatch), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayProbeMatch")]
    public interface IApplicationGatewayProbeMatch
    {
        /// <summary>A list of allowed status codes for this Health Probe.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#status_code ApplicationGateway#status_code}
        /// </remarks>
        [JsiiProperty(name: "statusCode", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] StatusCode
        {
            get;
        }

        /// <summary>A snippet from the Response Body which must be present in the Response.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#body ApplicationGateway#body}
        /// </remarks>
        [JsiiProperty(name: "body", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Body
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayProbeMatch), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayProbeMatch")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayProbeMatch
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of allowed status codes for this Health Probe.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#status_code ApplicationGateway#status_code}
            /// </remarks>
            [JsiiProperty(name: "statusCode", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] StatusCode
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>A snippet from the Response Body which must be present in the Response.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#body ApplicationGateway#body}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "body", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Body
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
