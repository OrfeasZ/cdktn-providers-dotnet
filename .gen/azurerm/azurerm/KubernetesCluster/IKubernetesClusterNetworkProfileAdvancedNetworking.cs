using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterNetworkProfileAdvancedNetworking), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterNetworkProfileAdvancedNetworking")]
    public interface IKubernetesClusterNetworkProfileAdvancedNetworking
    {
        /// <summary>Whether observability is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#observability_enabled KubernetesCluster#observability_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "observabilityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ObservabilityEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether security is enabled.</summary>
        /// <remarks>
        /// This can only be enabled (set to <c>true</c>) when <c>network_plugin</c> is set to <c>azure</c> and <c>network_data_plane</c> is set to <c>cilium</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#security_enabled KubernetesCluster#security_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "securityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? SecurityEnabled
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterNetworkProfileAdvancedNetworking), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterNetworkProfileAdvancedNetworking")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterNetworkProfileAdvancedNetworking
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether observability is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#observability_enabled KubernetesCluster#observability_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "observabilityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? ObservabilityEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether security is enabled.</summary>
            /// <remarks>
            /// This can only be enabled (set to <c>true</c>) when <c>network_plugin</c> is set to <c>azure</c> and <c>network_data_plane</c> is set to <c>cilium</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#security_enabled KubernetesCluster#security_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "securityEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? SecurityEnabled
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
