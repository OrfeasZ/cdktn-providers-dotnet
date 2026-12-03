using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterMaintenanceWindowAllowed), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterMaintenanceWindowAllowed")]
    public interface IKubernetesClusterMaintenanceWindowAllowed
    {
        /// <summary>A day in a week.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#day KubernetesCluster#day}
        /// </remarks>
        [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
        string Day
        {
            get;
        }

        /// <summary>An array of hour slots in a day.</summary>
        /// <remarks>
        /// For example, specifying <c>1</c> will allow maintenance from 1:00am to 2:00am. Specifying <c>1</c>, <c>2</c> will allow maintenance from 1:00am to 3:00am.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#hours KubernetesCluster#hours}
        /// </remarks>
        [JsiiProperty(name: "hours", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        double[] Hours
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterMaintenanceWindowAllowed), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterMaintenanceWindowAllowed")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAllowed
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A day in a week.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#day KubernetesCluster#day}
            /// </remarks>
            [JsiiProperty(name: "day", typeJson: "{\"primitive\":\"string\"}")]
            public string Day
            {
                get => GetInstanceProperty<string>()!;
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
                get => GetInstanceProperty<double[]>()!;
            }
        }
    }
}
