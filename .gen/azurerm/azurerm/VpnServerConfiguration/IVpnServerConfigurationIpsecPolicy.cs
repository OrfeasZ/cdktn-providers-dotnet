using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VpnServerConfiguration
{
    [JsiiInterface(nativeType: typeof(IVpnServerConfigurationIpsecPolicy), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationIpsecPolicy")]
    public interface IVpnServerConfigurationIpsecPolicy
    {
        /// <summary>The DH Group, used in IKE Phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#dh_group VpnServerConfiguration#dh_group}
        /// </remarks>
        [JsiiProperty(name: "dhGroup", typeJson: "{\"primitive\":\"string\"}")]
        string DhGroup
        {
            get;
        }

        /// <summary>The IKE encryption algorithm, used for IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ike_encryption VpnServerConfiguration#ike_encryption}
        /// </remarks>
        [JsiiProperty(name: "ikeEncryption", typeJson: "{\"primitive\":\"string\"}")]
        string IkeEncryption
        {
            get;
        }

        /// <summary>The IKE encryption integrity algorithm, used for IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ike_integrity VpnServerConfiguration#ike_integrity}
        /// </remarks>
        [JsiiProperty(name: "ikeIntegrity", typeJson: "{\"primitive\":\"string\"}")]
        string IkeIntegrity
        {
            get;
        }

        /// <summary>The IPSec encryption algorithm, used for IKE phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ipsec_encryption VpnServerConfiguration#ipsec_encryption}
        /// </remarks>
        [JsiiProperty(name: "ipsecEncryption", typeJson: "{\"primitive\":\"string\"}")]
        string IpsecEncryption
        {
            get;
        }

        /// <summary>The IPSec integrity algorithm, used for IKE phase 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ipsec_integrity VpnServerConfiguration#ipsec_integrity}
        /// </remarks>
        [JsiiProperty(name: "ipsecIntegrity", typeJson: "{\"primitive\":\"string\"}")]
        string IpsecIntegrity
        {
            get;
        }

        /// <summary>The Pfs Group, used in IKE Phase 2.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#pfs_group VpnServerConfiguration#pfs_group}
        /// </remarks>
        [JsiiProperty(name: "pfsGroup", typeJson: "{\"primitive\":\"string\"}")]
        string PfsGroup
        {
            get;
        }

        /// <summary>The IPSec Security Association payload size in KB for a Site-to-Site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#sa_data_size_kilobytes VpnServerConfiguration#sa_data_size_kilobytes}
        /// </remarks>
        [JsiiProperty(name: "saDataSizeKilobytes", typeJson: "{\"primitive\":\"number\"}")]
        double SaDataSizeKilobytes
        {
            get;
        }

        /// <summary>The IPSec Security Association lifetime in seconds for a Site-to-Site VPN tunnel.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#sa_lifetime_seconds VpnServerConfiguration#sa_lifetime_seconds}
        /// </remarks>
        [JsiiProperty(name: "saLifetimeSeconds", typeJson: "{\"primitive\":\"number\"}")]
        double SaLifetimeSeconds
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IVpnServerConfigurationIpsecPolicy), fullyQualifiedName: "azurerm.vpnServerConfiguration.VpnServerConfigurationIpsecPolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.VpnServerConfiguration.IVpnServerConfigurationIpsecPolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The DH Group, used in IKE Phase 1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#dh_group VpnServerConfiguration#dh_group}
            /// </remarks>
            [JsiiProperty(name: "dhGroup", typeJson: "{\"primitive\":\"string\"}")]
            public string DhGroup
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The IKE encryption algorithm, used for IKE Phase 2.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ike_encryption VpnServerConfiguration#ike_encryption}
            /// </remarks>
            [JsiiProperty(name: "ikeEncryption", typeJson: "{\"primitive\":\"string\"}")]
            public string IkeEncryption
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The IKE encryption integrity algorithm, used for IKE Phase 2.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ike_integrity VpnServerConfiguration#ike_integrity}
            /// </remarks>
            [JsiiProperty(name: "ikeIntegrity", typeJson: "{\"primitive\":\"string\"}")]
            public string IkeIntegrity
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The IPSec encryption algorithm, used for IKE phase 1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ipsec_encryption VpnServerConfiguration#ipsec_encryption}
            /// </remarks>
            [JsiiProperty(name: "ipsecEncryption", typeJson: "{\"primitive\":\"string\"}")]
            public string IpsecEncryption
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The IPSec integrity algorithm, used for IKE phase 1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#ipsec_integrity VpnServerConfiguration#ipsec_integrity}
            /// </remarks>
            [JsiiProperty(name: "ipsecIntegrity", typeJson: "{\"primitive\":\"string\"}")]
            public string IpsecIntegrity
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Pfs Group, used in IKE Phase 2.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#pfs_group VpnServerConfiguration#pfs_group}
            /// </remarks>
            [JsiiProperty(name: "pfsGroup", typeJson: "{\"primitive\":\"string\"}")]
            public string PfsGroup
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The IPSec Security Association payload size in KB for a Site-to-Site VPN tunnel.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#sa_data_size_kilobytes VpnServerConfiguration#sa_data_size_kilobytes}
            /// </remarks>
            [JsiiProperty(name: "saDataSizeKilobytes", typeJson: "{\"primitive\":\"number\"}")]
            public double SaDataSizeKilobytes
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The IPSec Security Association lifetime in seconds for a Site-to-Site VPN tunnel.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/vpn_server_configuration#sa_lifetime_seconds VpnServerConfiguration#sa_lifetime_seconds}
            /// </remarks>
            [JsiiProperty(name: "saLifetimeSeconds", typeJson: "{\"primitive\":\"number\"}")]
            public double SaLifetimeSeconds
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
