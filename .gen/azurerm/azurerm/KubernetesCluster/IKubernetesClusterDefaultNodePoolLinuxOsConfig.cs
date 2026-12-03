using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    [JsiiInterface(nativeType: typeof(IKubernetesClusterDefaultNodePoolLinuxOsConfig), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfig")]
    public interface IKubernetesClusterDefaultNodePoolLinuxOsConfig
    {
        /// <summary>The size of the swap file on each node in MB.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#swap_file_size_mb KubernetesCluster#swap_file_size_mb}
        /// </remarks>
        [JsiiProperty(name: "swapFileSizeMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SwapFileSizeMb
        {
            get
            {
                return null;
            }
        }

        /// <summary>sysctl_config block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#sysctl_config KubernetesCluster#sysctl_config}
        /// </remarks>
        [JsiiProperty(name: "sysctlConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig? SysctlConfig
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Transparent Huge Page configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#transparent_huge_page KubernetesCluster#transparent_huge_page}
        /// </remarks>
        [JsiiProperty(name: "transparentHugePage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TransparentHugePage
        {
            get
            {
                return null;
            }
        }

        /// <summary>The defrag configuration for Transparent Huge Page.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#transparent_huge_page_defrag KubernetesCluster#transparent_huge_page_defrag}
        /// </remarks>
        [JsiiProperty(name: "transparentHugePageDefrag", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TransparentHugePageDefrag
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesClusterDefaultNodePoolLinuxOsConfig), fullyQualifiedName: "azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The size of the swap file on each node in MB.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#swap_file_size_mb KubernetesCluster#swap_file_size_mb}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "swapFileSizeMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SwapFileSizeMb
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>sysctl_config block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#sysctl_config KubernetesCluster#sysctl_config}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sysctlConfig", typeJson: "{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig\"}", isOptional: true)]
            public azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig? SysctlConfig
            {
                get => GetInstanceProperty<azurerm.KubernetesCluster.IKubernetesClusterDefaultNodePoolLinuxOsConfigSysctlConfig?>();
            }

            /// <summary>The Transparent Huge Page configuration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#transparent_huge_page KubernetesCluster#transparent_huge_page}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "transparentHugePage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TransparentHugePage
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The defrag configuration for Transparent Huge Page.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#transparent_huge_page_defrag KubernetesCluster#transparent_huge_page_defrag}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "transparentHugePageDefrag", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TransparentHugePageDefrag
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
