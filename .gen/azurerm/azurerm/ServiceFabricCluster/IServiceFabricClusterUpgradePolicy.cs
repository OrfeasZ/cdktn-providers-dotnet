using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterUpgradePolicy), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicy")]
    public interface IServiceFabricClusterUpgradePolicy
    {
        /// <summary>delta_health_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#delta_health_policy ServiceFabricCluster#delta_health_policy}
        /// </remarks>
        [JsiiProperty(name: "deltaHealthPolicy", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyDeltaHealthPolicy\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyDeltaHealthPolicy? DeltaHealthPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether to restart the Service Fabric node even if only dynamic configurations have changed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#force_restart_enabled ServiceFabricCluster#force_restart_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "forceRestartEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? ForceRestartEnabled
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, after which Service Fabric retries the health check if the previous health check fails.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_retry_timeout ServiceFabricCluster#health_check_retry_timeout}
        /// </remarks>
        [JsiiProperty(name: "healthCheckRetryTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HealthCheckRetryTimeout
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits to verify that the cluster is stable before it continues to the next upgrade domain or completes the upgrade.</summary>
        /// <remarks>
        /// This wait duration prevents undetected changes of health right after the health check is performed.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_stable_duration ServiceFabricCluster#health_check_stable_duration}
        /// </remarks>
        [JsiiProperty(name: "healthCheckStableDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HealthCheckStableDuration
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits before it performs the initial health check after it finishes the upgrade on the upgrade domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_wait_duration ServiceFabricCluster#health_check_wait_duration}
        /// </remarks>
        [JsiiProperty(name: "healthCheckWaitDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HealthCheckWaitDuration
        {
            get
            {
                return null;
            }
        }

        /// <summary>health_policy block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_policy ServiceFabricCluster#health_policy}
        /// </remarks>
        [JsiiProperty(name: "healthPolicy", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyHealthPolicy\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyHealthPolicy? HealthPolicy
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric takes to upgrade a single upgrade domain.</summary>
        /// <remarks>
        /// After this period, the upgrade fails.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_domain_timeout ServiceFabricCluster#upgrade_domain_timeout}
        /// </remarks>
        [JsiiProperty(name: "upgradeDomainTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UpgradeDomainTimeout
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits for a replica set to reconfigure into a safe state, if it is not already in a safe state, before Service Fabric proceeds with the upgrade.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_replica_set_check_timeout ServiceFabricCluster#upgrade_replica_set_check_timeout}
        /// </remarks>
        [JsiiProperty(name: "upgradeReplicaSetCheckTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UpgradeReplicaSetCheckTimeout
        {
            get
            {
                return null;
            }
        }

        /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric takes for the entire upgrade.</summary>
        /// <remarks>
        /// After this period, the upgrade fails.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_timeout ServiceFabricCluster#upgrade_timeout}
        /// </remarks>
        [JsiiProperty(name: "upgradeTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UpgradeTimeout
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterUpgradePolicy), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>delta_health_policy block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#delta_health_policy ServiceFabricCluster#delta_health_policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "deltaHealthPolicy", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyDeltaHealthPolicy\"}", isOptional: true)]
            public azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyDeltaHealthPolicy? DeltaHealthPolicy
            {
                get => GetInstanceProperty<azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyDeltaHealthPolicy?>();
            }

            /// <summary>Whether to restart the Service Fabric node even if only dynamic configurations have changed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#force_restart_enabled ServiceFabricCluster#force_restart_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forceRestartEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? ForceRestartEnabled
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, after which Service Fabric retries the health check if the previous health check fails.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_retry_timeout ServiceFabricCluster#health_check_retry_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "healthCheckRetryTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HealthCheckRetryTimeout
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits to verify that the cluster is stable before it continues to the next upgrade domain or completes the upgrade.</summary>
            /// <remarks>
            /// This wait duration prevents undetected changes of health right after the health check is performed.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_stable_duration ServiceFabricCluster#health_check_stable_duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "healthCheckStableDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HealthCheckStableDuration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits before it performs the initial health check after it finishes the upgrade on the upgrade domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_check_wait_duration ServiceFabricCluster#health_check_wait_duration}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "healthCheckWaitDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HealthCheckWaitDuration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>health_policy block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#health_policy ServiceFabricCluster#health_policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "healthPolicy", typeJson: "{\"fqn\":\"azurerm.serviceFabricCluster.ServiceFabricClusterUpgradePolicyHealthPolicy\"}", isOptional: true)]
            public azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyHealthPolicy? HealthPolicy
            {
                get => GetInstanceProperty<azurerm.ServiceFabricCluster.IServiceFabricClusterUpgradePolicyHealthPolicy?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric takes to upgrade a single upgrade domain.</summary>
            /// <remarks>
            /// After this period, the upgrade fails.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_domain_timeout ServiceFabricCluster#upgrade_domain_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "upgradeDomainTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UpgradeDomainTimeout
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric waits for a replica set to reconfigure into a safe state, if it is not already in a safe state, before Service Fabric proceeds with the upgrade.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_replica_set_check_timeout ServiceFabricCluster#upgrade_replica_set_check_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "upgradeReplicaSetCheckTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UpgradeReplicaSetCheckTimeout
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The duration, in `hh:mm:ss` string format, that Service Fabric takes for the entire upgrade.</summary>
            /// <remarks>
            /// After this period, the upgrade fails.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#upgrade_timeout ServiceFabricCluster#upgrade_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "upgradeTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UpgradeTimeout
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
