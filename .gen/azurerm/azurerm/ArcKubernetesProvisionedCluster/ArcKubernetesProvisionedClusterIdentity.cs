using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ArcKubernetesProvisionedCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.arcKubernetesProvisionedCluster.ArcKubernetesProvisionedClusterIdentity")]
    public class ArcKubernetesProvisionedClusterIdentity : azurerm.ArcKubernetesProvisionedCluster.IArcKubernetesProvisionedClusterIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/arc_kubernetes_provisioned_cluster#type ArcKubernetesProvisionedCluster#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }
    }
}
