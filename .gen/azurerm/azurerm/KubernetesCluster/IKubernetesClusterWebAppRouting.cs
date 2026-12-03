using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterWebAppRouting), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterWebAppRouting")]
    public interface IKubernetesClusterWebAppRouting
    {
        /// <summary>The list of the DNS Zone IDs in which DNS entries are created for applications deployed to the cluster when Web App Routing is enabled.</summary>
        /// <remarks>
        /// If not using Bring-Your-Own DNS zones this property should be set to an empty list.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#dns_zone_ids KubernetesCluster#dns_zone_ids}
        /// </remarks>
        [JsiiProperty(name: "dnsZoneIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] DnsZoneIds
        {
            get;
        }

        /// <summary>The ingress type for the default `NginxIngressController` custom resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#default_nginx_controller KubernetesCluster#default_nginx_controller}
        /// </remarks>
        [JsiiProperty(name: "defaultNginxController", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DefaultNginxController
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterWebAppRouting), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterWebAppRouting")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterWebAppRouting
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The list of the DNS Zone IDs in which DNS entries are created for applications deployed to the cluster when Web App Routing is enabled.</summary>
            /// <remarks>
            /// If not using Bring-Your-Own DNS zones this property should be set to an empty list.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#dns_zone_ids KubernetesCluster#dns_zone_ids}
            /// </remarks>
            [JsiiProperty(name: "dnsZoneIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] DnsZoneIds
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>The ingress type for the default `NginxIngressController` custom resource.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#default_nginx_controller KubernetesCluster#default_nginx_controller}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "defaultNginxController", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DefaultNginxController
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
