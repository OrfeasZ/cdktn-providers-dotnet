using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciNetworkInterface
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.stackHciNetworkInterface.StackHciNetworkInterfaceIpConfiguration")]
    public class StackHciNetworkInterfaceIpConfiguration : azurerm.StackHciNetworkInterface.IStackHciNetworkInterfaceIpConfiguration
    {
        /// <summary>The ID of the Stack HCI Logical Network.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_network_interface#subnet_id StackHciNetworkInterface#subnet_id}
        /// </remarks>
        [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}")]
        public string SubnetId
        {
            get;
            set;
        }

        /// <summary>The IPv4 address of the IP configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_network_interface#private_ip_address StackHciNetworkInterface#private_ip_address}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateIpAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateIpAddress
        {
            get;
            set;
        }
    }
}
