using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StackHciLogicalNetwork
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.stackHciLogicalNetwork.StackHciLogicalNetworkSubnetIpPool")]
    public class StackHciLogicalNetworkSubnetIpPool : azurerm.StackHciLogicalNetwork.IStackHciLogicalNetworkSubnetIpPool
    {
        /// <summary>The IPv4 address of the end of the IP address pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_logical_network#end StackHciLogicalNetwork#end}
        /// </remarks>
        [JsiiProperty(name: "end", typeJson: "{\"primitive\":\"string\"}")]
        public string End
        {
            get;
            set;
        }

        /// <summary>The IPv4 address of the start of the IP address pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/stack_hci_logical_network#start StackHciLogicalNetwork#start}
        /// </remarks>
        [JsiiProperty(name: "start", typeJson: "{\"primitive\":\"string\"}")]
        public string Start
        {
            get;
            set;
        }
    }
}
