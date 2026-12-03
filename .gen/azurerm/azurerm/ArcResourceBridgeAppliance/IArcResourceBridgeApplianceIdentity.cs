using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ArcResourceBridgeAppliance
{
    [JsiiInterface(nativeType: typeof(IArcResourceBridgeApplianceIdentity), fullyQualifiedName: "azurerm.arcResourceBridgeAppliance.ArcResourceBridgeApplianceIdentity")]
    public interface IArcResourceBridgeApplianceIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/arc_resource_bridge_appliance#type ArcResourceBridgeAppliance#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IArcResourceBridgeApplianceIdentity), fullyQualifiedName: "azurerm.arcResourceBridgeAppliance.ArcResourceBridgeApplianceIdentity")]
        internal sealed class _Proxy : DeputyBase, azurerm.ArcResourceBridgeAppliance.IArcResourceBridgeApplianceIdentity
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/arc_resource_bridge_appliance#type ArcResourceBridgeAppliance#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
