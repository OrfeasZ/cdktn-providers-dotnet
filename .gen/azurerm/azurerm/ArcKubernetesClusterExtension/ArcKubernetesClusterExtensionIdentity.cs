using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ArcKubernetesClusterExtension
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.arcKubernetesClusterExtension.ArcKubernetesClusterExtensionIdentity")]
    public class ArcKubernetesClusterExtensionIdentity : azurerm.ArcKubernetesClusterExtension.IArcKubernetesClusterExtensionIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/arc_kubernetes_cluster_extension#type ArcKubernetesClusterExtension#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
