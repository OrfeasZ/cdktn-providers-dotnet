using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualHubConnection
{
    [JsiiInterface(nativeType: typeof(IVirtualHubConnectionRoutingStaticVnetRoute), fullyQualifiedName: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingStaticVnetRoute")]
    public interface IVirtualHubConnectionRoutingStaticVnetRoute
    {
        /// <summary>A list of CIDR Ranges which should be used as Address Prefixes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#address_prefixes VirtualHubConnection#address_prefixes}
        /// </remarks>
        [JsiiProperty(name: "addressPrefixes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? AddressPrefixes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name which should be used for this Static Route.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#name VirtualHubConnection#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>The IP Address which should be used for the Next Hop.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#next_hop_ip_address VirtualHubConnection#next_hop_ip_address}
        /// </remarks>
        [JsiiProperty(name: "nextHopIpAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NextHopIpAddress
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualHubConnectionRoutingStaticVnetRoute), fullyQualifiedName: "azurerm.virtualHubConnection.VirtualHubConnectionRoutingStaticVnetRoute")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualHubConnection.IVirtualHubConnectionRoutingStaticVnetRoute
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of CIDR Ranges which should be used as Address Prefixes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#address_prefixes VirtualHubConnection#address_prefixes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "addressPrefixes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? AddressPrefixes
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The name which should be used for this Static Route.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#name VirtualHubConnection#name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The IP Address which should be used for the Next Hop.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_hub_connection#next_hop_ip_address VirtualHubConnection#next_hop_ip_address}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nextHopIpAddress", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NextHopIpAddress
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
