using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetwork
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualNetwork.VirtualNetworkEncryption")]
    public class VirtualNetworkEncryption : azurerm.VirtualNetwork.IVirtualNetworkEncryption
    {
        /// <summary>Whether the encrypted Virtual Network allows VM that does not support encryption.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network#enforcement VirtualNetwork#enforcement}
        /// </remarks>
        [JsiiProperty(name: "enforcement", typeJson: "{\"primitive\":\"string\"}")]
        public string Enforcement
        {
            get;
            set;
        }
    }
}
