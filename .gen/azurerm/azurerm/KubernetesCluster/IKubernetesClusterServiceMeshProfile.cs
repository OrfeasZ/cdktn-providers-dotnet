using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterServiceMeshProfile), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterServiceMeshProfile")]
    public interface IKubernetesClusterServiceMeshProfile
    {
        /// <summary>The mode of the service mesh.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#mode KubernetesCluster#mode}
        /// </remarks>
        [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
        string Mode
        {
            get;
        }

        /// <summary>One to two Istio control plane revisions for managing minor upgrades using the canary upgrade process.</summary>
        /// <remarks>
        /// For example, create the resource with <c>revisions</c> set to <c>["asm-1-27"]</c>. To start the canary upgrade, change <c>revisions</c> to <c>["asm-1-27", "asm-1-28"]</c>. To roll back the canary upgrade, revert to <c>["asm-1-27"]</c>. To confirm the upgrade, change to <c>["asm-1-28"]</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#revisions KubernetesCluster#revisions}
        /// </remarks>
        [JsiiProperty(name: "revisions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Revisions
        {
            get;
        }

        /// <summary>certificate_authority block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#certificate_authority KubernetesCluster#certificate_authority}
        /// </remarks>
        [JsiiProperty(name: "certificateAuthority", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterServiceMeshProfileCertificateAuthority\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterServiceMeshProfileCertificateAuthority? CertificateAuthority
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Istio External Ingress Gateway is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#external_ingress_gateway_enabled KubernetesCluster#external_ingress_gateway_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "externalIngressGatewayEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ExternalIngressGatewayEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Istio Internal Ingress Gateway is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#internal_ingress_gateway_enabled KubernetesCluster#internal_ingress_gateway_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "internalIngressGatewayEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? InternalIngressGatewayEnabled
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterServiceMeshProfile), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterServiceMeshProfile")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterServiceMeshProfile
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The mode of the service mesh.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#mode KubernetesCluster#mode}
            /// </remarks>
            [JsiiProperty(name: "mode", typeJson: "{\"primitive\":\"string\"}")]
            public string Mode
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>One to two Istio control plane revisions for managing minor upgrades using the canary upgrade process.</summary>
            /// <remarks>
            /// For example, create the resource with <c>revisions</c> set to <c>["asm-1-27"]</c>. To start the canary upgrade, change <c>revisions</c> to <c>["asm-1-27", "asm-1-28"]</c>. To roll back the canary upgrade, revert to <c>["asm-1-27"]</c>. To confirm the upgrade, change to <c>["asm-1-28"]</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#revisions KubernetesCluster#revisions}
            /// </remarks>
            [JsiiProperty(name: "revisions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Revisions
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>certificate_authority block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#certificate_authority KubernetesCluster#certificate_authority}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "certificateAuthority", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterServiceMeshProfileCertificateAuthority\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterServiceMeshProfileCertificateAuthority? CertificateAuthority
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterServiceMeshProfileCertificateAuthority?>();
            }

            /// <summary>Whether Istio External Ingress Gateway is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#external_ingress_gateway_enabled KubernetesCluster#external_ingress_gateway_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "externalIngressGatewayEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? ExternalIngressGatewayEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Whether Istio Internal Ingress Gateway is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#internal_ingress_gateway_enabled KubernetesCluster#internal_ingress_gateway_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "internalIngressGatewayEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? InternalIngressGatewayEnabled
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
