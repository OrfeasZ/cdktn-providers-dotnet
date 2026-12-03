using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayFrontendIpConfiguration")]
    public class ApplicationGatewayFrontendIpConfiguration : azurerm.ApplicationGateway.IApplicationGatewayFrontendIpConfiguration
    {
        /// <summary>The name of the Frontend IP Configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The Private IP Address to use for the Application Gateway.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#private_ip_address ApplicationGateway#private_ip_address}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateIpAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateIpAddress
        {
            get;
            set;
        }

        /// <summary>The Allocation Method for the Private IP Address.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#private_ip_address_allocation ApplicationGateway#private_ip_address_allocation}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateIpAddressAllocation", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateIpAddressAllocation
        {
            get;
            set;
        }

        /// <summary>The name of the Private Link configuration to use for this frontend IP configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#private_link_configuration_name ApplicationGateway#private_link_configuration_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateLinkConfigurationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateLinkConfigurationName
        {
            get;
            set;
        }

        /// <summary>The ID of a Public IP Address which the Application Gateway should use.</summary>
        /// <remarks>
        /// The allocation method for the Public IP Address depends on the <c>sku</c> of this Application Gateway. Refer to the <a href="https://learn.microsoft.com/azure/virtual-network/public-ip-addresses#application-gateways">Azure documentation for public IP addresses</a> for details.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#public_ip_address_id ApplicationGateway#public_ip_address_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "publicIpAddressId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PublicIpAddressId
        {
            get;
            set;
        }

        /// <summary>The ID of the Subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#subnet_id ApplicationGateway#subnet_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SubnetId
        {
            get;
            set;
        }
    }
}
