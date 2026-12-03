using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateEndpoint
{
    [JsiiInterface(nativeType: typeof(IPrivateEndpointPrivateDnsZoneGroup), fullyQualifiedName: "azurerm.privateEndpoint.PrivateEndpointPrivateDnsZoneGroup")]
    public interface IPrivateEndpointPrivateDnsZoneGroup
    {
        /// <summary>The Name of the Private DNS Zone Group.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The list of Private DNS Zones to include within the `private_dns_zone_group`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_dns_zone_ids PrivateEndpoint#private_dns_zone_ids}
        /// </remarks>
        [JsiiProperty(name: "privateDnsZoneIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] PrivateDnsZoneIds
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IPrivateEndpointPrivateDnsZoneGroup), fullyQualifiedName: "azurerm.privateEndpoint.PrivateEndpointPrivateDnsZoneGroup")]
        internal sealed class _Proxy : DeputyBase, azurerm.PrivateEndpoint.IPrivateEndpointPrivateDnsZoneGroup
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the Private DNS Zone Group.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The list of Private DNS Zones to include within the `private_dns_zone_group`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_dns_zone_ids PrivateEndpoint#private_dns_zone_ids}
            /// </remarks>
            [JsiiProperty(name: "privateDnsZoneIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] PrivateDnsZoneIds
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
