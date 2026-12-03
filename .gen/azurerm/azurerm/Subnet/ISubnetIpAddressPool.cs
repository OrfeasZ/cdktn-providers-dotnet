using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.Subnet
{
    [JsiiInterface(nativeType: typeof(ISubnetIpAddressPool), fullyQualifiedName: "azurerm.subnet.SubnetIpAddressPool")]
    public interface ISubnetIpAddressPool
    {
        /// <summary>The ID of the Network Manager IP Address Management (IPAM) Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subnet#id Subnet#id}
        ///
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        string Id
        {
            get;
        }

        /// <summary>The number of IP addresses to allocated to the subnet.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subnet#number_of_ip_addresses Subnet#number_of_ip_addresses}
        /// </remarks>
        [JsiiProperty(name: "numberOfIpAddresses", typeJson: "{\"primitive\":\"string\"}")]
        string NumberOfIpAddresses
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISubnetIpAddressPool), fullyQualifiedName: "azurerm.subnet.SubnetIpAddressPool")]
        internal sealed class _Proxy : DeputyBase, azurerm.Subnet.ISubnetIpAddressPool
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the Network Manager IP Address Management (IPAM) Pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subnet#id Subnet#id}
            ///
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
            public string Id
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The number of IP addresses to allocated to the subnet.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/subnet#number_of_ip_addresses Subnet#number_of_ip_addresses}
            /// </remarks>
            [JsiiProperty(name: "numberOfIpAddresses", typeJson: "{\"primitive\":\"string\"}")]
            public string NumberOfIpAddresses
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
