using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterMaintenanceWindowAllowed")]
    public class KubernetesClusterMaintenanceWindowAllowed : azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAllowed
    {
        /// <summary>A day in a week.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#day KubernetesCluster#day}
        /// </remarks>
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
        public string Day
        {
            get;
            set;
        }

        /// <summary>An array of hour slots in a day.</summary>
        /// <remarks>
        /// For example, specifying <c>1</c> will allow maintenance from 1:00am to 2:00am. Specifying <c>1</c>, <c>2</c> will allow maintenance from 1:00am to 3:00am.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#hours KubernetesCluster#hours}
        /// </remarks>
        [JsiiProperty(name: "hours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        public double[] Hours
        {
            get;
            set;
        }
    }
}
