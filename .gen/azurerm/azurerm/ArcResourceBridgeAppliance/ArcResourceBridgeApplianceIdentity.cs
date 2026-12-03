using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ArcResourceBridgeAppliance
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.arcResourceBridgeAppliance.ArcResourceBridgeApplianceIdentity")]
    public class ArcResourceBridgeApplianceIdentity : azurerm.ArcResourceBridgeAppliance.IArcResourceBridgeApplianceIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/arc_resource_bridge_appliance#type ArcResourceBridgeAppliance#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
