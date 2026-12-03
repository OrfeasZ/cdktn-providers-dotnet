using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualNetworkGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.virtualNetworkGateway.VirtualNetworkGatewayVpnClientConfigurationIpsecPolicy")]
    public class VirtualNetworkGatewayVpnClientConfigurationIpsecPolicy : azurerm.VirtualNetworkGateway.IVirtualNetworkGatewayVpnClientConfigurationIpsecPolicy
    {
        /// <summary>The DH Group, used in IKE Phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#dh_group VirtualNetworkGateway#dh_group}
        /// </remarks>
        [JsiiProperty(name: "dhGroup", typeJson: "{\"primitive\":\"string\"}")]
        public string DhGroup
        {
            get;
            set;
        }

        /// <summary>The IKE encryption algorithm, used for IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#ike_encryption VirtualNetworkGateway#ike_encryption}
        /// </remarks>
        [JsiiProperty(name: "ikeEncryption", typeJson: "{\"primitive\":\"string\"}")]
        public string IkeEncryption
        {
            get;
            set;
        }

        /// <summary>The IKE encryption integrity algorithm, used for IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#ike_integrity VirtualNetworkGateway#ike_integrity}
        /// </remarks>
        [JsiiProperty(name: "ikeIntegrity", typeJson: "{\"primitive\":\"string\"}")]
        public string IkeIntegrity
        {
            get;
            set;
        }

        /// <summary>The IPSec encryption algorithm, used for IKE phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#ipsec_encryption VirtualNetworkGateway#ipsec_encryption}
        /// </remarks>
        [JsiiProperty(name: "ipsecEncryption", typeJson: "{\"primitive\":\"string\"}")]
        public string IpsecEncryption
        {
            get;
            set;
        }

        /// <summary>The IPSec integrity algorithm, used for IKE phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#ipsec_integrity VirtualNetworkGateway#ipsec_integrity}
        /// </remarks>
        [JsiiProperty(name: "ipsecIntegrity", typeJson: "{\"primitive\":\"string\"}")]
        public string IpsecIntegrity
        {
            get;
            set;
        }

        /// <summary>The Pfs Group, used in IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#pfs_group VirtualNetworkGateway#pfs_group}
        /// </remarks>
        [JsiiProperty(name: "pfsGroup", typeJson: "{\"primitive\":\"string\"}")]
        public string PfsGroup
        {
            get;
            set;
        }

        /// <summary>The IPSec Security Association payload size in KB for a Site-to-Site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#sa_data_size_in_kilobytes VirtualNetworkGateway#sa_data_size_in_kilobytes}
        /// </remarks>
        [JsiiProperty(name: "saDataSizeInKilobytes", typeJson: "{\"primitive\":\"number\"}")]
        public double SaDataSizeInKilobytes
        {
            get;
            set;
        }

        /// <summary>The IPSec Security Association lifetime in seconds for a Site-to-Site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_network_gateway#sa_lifetime_in_seconds VirtualNetworkGateway#sa_lifetime_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "saLifetimeInSeconds", typeJson: "{\"primitive\":\"number\"}")]
        public double SaLifetimeInSeconds
        {
            get;
            set;
        }
    }
}
