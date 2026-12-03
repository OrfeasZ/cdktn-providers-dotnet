using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SiteRecoveryReplicationRecoveryPlan
{
    [JsiiInterface(nativeType: typeof(ISiteRecoveryReplicationRecoveryPlanAzureToAzureSettings), fullyQualifiedName: "azurerm.siteRecoveryReplicationRecoveryPlan.SiteRecoveryReplicationRecoveryPlanAzureToAzureSettings")]
    public interface ISiteRecoveryReplicationRecoveryPlanAzureToAzureSettings
    {
        /// <summary>The Edge Zone within the Azure Region where the VM exists.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#primary_edge_zone SiteRecoveryReplicationRecoveryPlan#primary_edge_zone}
        /// </remarks>
        [JsiiProperty(name: "primaryEdgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PrimaryEdgeZone
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Availability Zone in which the VM is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#primary_zone SiteRecoveryReplicationRecoveryPlan#primary_zone}
        /// </remarks>
        [JsiiProperty(name: "primaryZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PrimaryZone
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Edge Zone within the Azure Region where the VM is recovered.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#recovery_edge_zone SiteRecoveryReplicationRecoveryPlan#recovery_edge_zone}
        /// </remarks>
        [JsiiProperty(name: "recoveryEdgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RecoveryEdgeZone
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Availability Zone in which the VM is recovered.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#recovery_zone SiteRecoveryReplicationRecoveryPlan#recovery_zone}
        /// </remarks>
        [JsiiProperty(name: "recoveryZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RecoveryZone
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISiteRecoveryReplicationRecoveryPlanAzureToAzureSettings), fullyQualifiedName: "azurerm.siteRecoveryReplicationRecoveryPlan.SiteRecoveryReplicationRecoveryPlanAzureToAzureSettings")]
        internal sealed class _Proxy : DeputyBase, azurerm.SiteRecoveryReplicationRecoveryPlan.ISiteRecoveryReplicationRecoveryPlanAzureToAzureSettings
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Edge Zone within the Azure Region where the VM exists.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#primary_edge_zone SiteRecoveryReplicationRecoveryPlan#primary_edge_zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "primaryEdgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PrimaryEdgeZone
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Availability Zone in which the VM is located.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#primary_zone SiteRecoveryReplicationRecoveryPlan#primary_zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "primaryZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PrimaryZone
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Edge Zone within the Azure Region where the VM is recovered.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#recovery_edge_zone SiteRecoveryReplicationRecoveryPlan#recovery_edge_zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "recoveryEdgeZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RecoveryEdgeZone
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Availability Zone in which the VM is recovered.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/site_recovery_replication_recovery_plan#recovery_zone SiteRecoveryReplicationRecoveryPlan#recovery_zone}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "recoveryZone", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RecoveryZone
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
