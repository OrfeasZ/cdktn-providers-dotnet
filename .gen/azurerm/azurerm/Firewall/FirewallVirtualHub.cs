using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Firewall
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.firewall.FirewallVirtualHub")]
    public class FirewallVirtualHub : azurerm.Firewall.IFirewallVirtualHub
    {
        /// <summary>The ID of the Virtual Hub where the Firewall resides in.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall#virtual_hub_id Firewall#virtual_hub_id}
        /// </remarks>
        [JsiiProperty(name: "virtualHubId", typeJson: "{\"primitive\":\"string\"}")]
        public string VirtualHubId
        {
            get;
            set;
        }

        /// <summary>The number of public IPs to assign to the Firewall.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/firewall#public_ip_count Firewall#public_ip_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "publicIpCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? PublicIpCount
        {
            get;
            set;
        }
    }
}
