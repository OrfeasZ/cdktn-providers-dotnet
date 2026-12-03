using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesAutomaticCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesAutomaticClusterApiServerAccess), fullyQualifiedName: "azurerm.kubernetesAutomaticCluster.KubernetesAutomaticClusterApiServerAccess")]
    public interface IKubernetesAutomaticClusterApiServerAccess
    {
        /// <summary>Set of authorized IP ranges to allow access to API server, e.g. `["198.51.100.0/24"]`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_automatic_cluster#authorized_ip_ranges KubernetesAutomaticCluster#authorized_ip_ranges}
        /// </remarks>
        [JsiiProperty(name: "authorizedIpRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? AuthorizedIpRanges
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Subnet where the API server endpoint is delegated to.</summary>
        /// <remarks>
        /// Is required for bring your own networking.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_automatic_cluster#subnet_id KubernetesAutomaticCluster#subnet_id}
        /// </remarks>
        [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SubnetId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesAutomaticClusterApiServerAccess), fullyQualifiedName: "azurerm.kubernetesAutomaticCluster.KubernetesAutomaticClusterApiServerAccess")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesAutomaticCluster.IKubernetesAutomaticClusterApiServerAccess
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Set of authorized IP ranges to allow access to API server, e.g. `["198.51.100.0/24"]`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_automatic_cluster#authorized_ip_ranges KubernetesAutomaticCluster#authorized_ip_ranges}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "authorizedIpRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? AuthorizedIpRanges
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>The ID of the Subnet where the API server endpoint is delegated to.</summary>
            /// <remarks>
            /// Is required for bring your own networking.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_automatic_cluster#subnet_id KubernetesAutomaticCluster#subnet_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SubnetId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
