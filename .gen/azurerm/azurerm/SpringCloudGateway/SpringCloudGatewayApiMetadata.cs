using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudGateway
{
    [JsiiByValue(fqn: "azurerm.springCloudGateway.SpringCloudGatewayApiMetadata")]
    public class SpringCloudGatewayApiMetadata : azurerm.SpringCloudGateway.ISpringCloudGatewayApiMetadata
    {
        /// <summary>Detailed description of the APIs available on the Gateway instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#description SpringCloudGateway#description}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Description
        {
            get;
            set;
        }

        /// <summary>Location of additional documentation for the APIs available on the Gateway instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#documentation_url SpringCloudGateway#documentation_url}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "documentationUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DocumentationUrl
        {
            get;
            set;
        }

        /// <summary>Base URL that API consumers will use to access APIs on the Gateway instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#server_url SpringCloudGateway#server_url}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "serverUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ServerUrl
        {
            get;
            set;
        }

        /// <summary>The title describing the context of the APIs available on the Gateway instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#title SpringCloudGateway#title}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "title", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Title
        {
            get;
            set;
        }

        /// <summary>The version of APIs available on this Gateway instance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#version SpringCloudGateway#version}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "version", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Version
        {
            get;
            set;
        }
    }
}
