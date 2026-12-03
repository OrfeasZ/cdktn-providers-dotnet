using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterMonitorMetrics")]
    public class KubernetesClusterMonitorMetrics : azurerm.KubernetesCluster.IKubernetesClusterMonitorMetrics
    {
        /// <summary>A comma-separated list of Kubernetes annotation keys that will be used in the resource's labels metric.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#annotations_allowed KubernetesCluster#annotations_allowed}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "annotationsAllowed", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AnnotationsAllowed
        {
            get;
            set;
        }

        /// <summary>A Comma-separated list of additional Kubernetes label keys that will be used in the resource's labels metric.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#labels_allowed KubernetesCluster#labels_allowed}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "labelsAllowed", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? LabelsAllowed
        {
            get;
            set;
        }
    }
}
