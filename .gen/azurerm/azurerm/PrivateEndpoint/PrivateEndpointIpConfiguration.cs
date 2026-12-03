using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateEndpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.privateEndpoint.PrivateEndpointIpConfiguration")]
    public class PrivateEndpointIpConfiguration : azurerm.PrivateEndpoint.IPrivateEndpointIpConfiguration
    {
        /// <summary>The Name of the IP Configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The static IP address within the Private Endpoint's subnet to be used.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_ip_address PrivateEndpoint#private_ip_address}
        /// </remarks>
        [JsiiProperty(name: "privateIpAddress", typeJson: "{\"primitive\":\"string\"}")]
        public string PrivateIpAddress
        {
            get;
            set;
        }

        /// <summary>The member name this IP address applies to.</summary>
        /// <remarks>
        /// If it is not specified, it will use the value of <c>subresource_name</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#member_name PrivateEndpoint#member_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "memberName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MemberName
        {
            get;
            set;
        }

        /// <summary>The subresource this IP address applies to. `subresource_names` corresponds to `group_id`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#subresource_name PrivateEndpoint#subresource_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subresourceName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SubresourceName
        {
            get;
            set;
        }
    }
}
