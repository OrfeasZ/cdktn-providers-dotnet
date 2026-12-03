using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnGatewayConnection
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.vpnGatewayConnection.VpnGatewayConnectionVpnLinkIpsecPolicy")]
    public class VpnGatewayConnectionVpnLinkIpsecPolicy : azurerm.VpnGatewayConnection.IVpnGatewayConnectionVpnLinkIpsecPolicy
    {
        /// <summary>The DH Group used in IKE Phase 1 for initial SA.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#dh_group VpnGatewayConnection#dh_group}
        /// </remarks>
        [JsiiProperty(name: "dhGroup", typeJson: "{\"primitive\":\"string\"}")]
        public string DhGroup
        {
            get;
            set;
        }

        /// <summary>The IPSec encryption algorithm (IKE phase 1).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#encryption_algorithm VpnGatewayConnection#encryption_algorithm}
        /// </remarks>
        [JsiiProperty(name: "encryptionAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        public string EncryptionAlgorithm
        {
            get;
            set;
        }

        /// <summary>The IKE encryption algorithm (IKE phase 2).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ike_encryption_algorithm VpnGatewayConnection#ike_encryption_algorithm}
        /// </remarks>
        [JsiiProperty(name: "ikeEncryptionAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        public string IkeEncryptionAlgorithm
        {
            get;
            set;
        }

        /// <summary>The IKE integrity algorithm (IKE phase 2).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#ike_integrity_algorithm VpnGatewayConnection#ike_integrity_algorithm}
        /// </remarks>
        [JsiiProperty(name: "ikeIntegrityAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        public string IkeIntegrityAlgorithm
        {
            get;
            set;
        }

        /// <summary>The IPSec integrity algorithm (IKE phase 1).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#integrity_algorithm VpnGatewayConnection#integrity_algorithm}
        /// </remarks>
        [JsiiProperty(name: "integrityAlgorithm", typeJson: "{\"primitive\":\"string\"}")]
        public string IntegrityAlgorithm
        {
            get;
            set;
        }

        /// <summary>The Pfs Group used in IKE Phase 2 for the new child SA.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#pfs_group VpnGatewayConnection#pfs_group}
        /// </remarks>
        [JsiiProperty(name: "pfsGroup", typeJson: "{\"primitive\":\"string\"}")]
        public string PfsGroup
        {
            get;
            set;
        }

        /// <summary>The IPSec Security Association (also called Quick Mode or Phase 2 SA) payload size in KB for the site to site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#sa_data_size_kb VpnGatewayConnection#sa_data_size_kb}
        /// </remarks>
        [JsiiProperty(name: "saDataSizeKb", typeJson: "{\"primitive\":\"number\"}")]
        public double SaDataSizeKb
        {
            get;
            set;
        }

        /// <summary>The IPSec Security Association (also called Quick Mode or Phase 2 SA) lifetime in seconds for the site to site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_gateway_connection#sa_lifetime_sec VpnGatewayConnection#sa_lifetime_sec}
        /// </remarks>
        [JsiiProperty(name: "saLifetimeSec", typeJson: "{\"primitive\":\"number\"}")]
        public double SaLifetimeSec
        {
            get;
            set;
        }
    }
}
