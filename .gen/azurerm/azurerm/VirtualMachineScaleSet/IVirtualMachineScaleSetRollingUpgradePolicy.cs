using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineScaleSet
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineScaleSetRollingUpgradePolicy), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetRollingUpgradePolicy")]
    public interface IVirtualMachineScaleSetRollingUpgradePolicy
    {
        /// <summary>The maximum percent of total Virtual Machine instances that will be upgraded simultaneously by the rolling upgrade in one batch.</summary>
        /// <remarks>
        /// As this is a maximum, unhealthy instances in previous or future batches can cause the percentage of instances in a batch to decrease to ensure higher reliability.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_batch_instance_percent VirtualMachineScaleSet#max_batch_instance_percent}
        /// </remarks>
        [JsiiProperty(name: "maxBatchInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxBatchInstancePercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum percentage of the total Virtual Machine instances in the scale set that can be simultaneously unhealthy, either as a result of being upgraded, or by being found in an unhealthy state by the Virtual Machine health checks before the rolling upgrade aborts.</summary>
        /// <remarks>
        /// This constraint will be checked before starting any batch.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_unhealthy_instance_percent VirtualMachineScaleSet#max_unhealthy_instance_percent}
        /// </remarks>
        [JsiiProperty(name: "maxUnhealthyInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnhealthyInstancePercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum percentage of upgraded Virtual Machine instances that can be found to be in an unhealthy state.</summary>
        /// <remarks>
        /// This check will happen after each batch is upgraded. If this percentage is ever exceeded, the rolling update aborts.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_unhealthy_upgraded_instance_percent VirtualMachineScaleSet#max_unhealthy_upgraded_instance_percent}
        /// </remarks>
        [JsiiProperty(name: "maxUnhealthyUpgradedInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxUnhealthyUpgradedInstancePercent
        {
            get
            {
                return null;
            }
        }

        /// <summary>The wait time between completing the update for all Virtual Machines in one batch and starting the next batch.</summary>
        /// <remarks>
        /// The time duration should be specified in ISO 8601 format for duration (<a href="https://en.wikipedia.org/wiki/ISO_8601#Durations">https://en.wikipedia.org/wiki/ISO_8601#Durations</a>).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#pause_time_between_batches VirtualMachineScaleSet#pause_time_between_batches}
        /// </remarks>
        [JsiiProperty(name: "pauseTimeBetweenBatches", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PauseTimeBetweenBatches
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineScaleSetRollingUpgradePolicy), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetRollingUpgradePolicy")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachineScaleSet.IVirtualMachineScaleSetRollingUpgradePolicy
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The maximum percent of total Virtual Machine instances that will be upgraded simultaneously by the rolling upgrade in one batch.</summary>
            /// <remarks>
            /// As this is a maximum, unhealthy instances in previous or future batches can cause the percentage of instances in a batch to decrease to ensure higher reliability.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_batch_instance_percent VirtualMachineScaleSet#max_batch_instance_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxBatchInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxBatchInstancePercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum percentage of the total Virtual Machine instances in the scale set that can be simultaneously unhealthy, either as a result of being upgraded, or by being found in an unhealthy state by the Virtual Machine health checks before the rolling upgrade aborts.</summary>
            /// <remarks>
            /// This constraint will be checked before starting any batch.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_unhealthy_instance_percent VirtualMachineScaleSet#max_unhealthy_instance_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnhealthyInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnhealthyInstancePercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum percentage of upgraded Virtual Machine instances that can be found to be in an unhealthy state.</summary>
            /// <remarks>
            /// This check will happen after each batch is upgraded. If this percentage is ever exceeded, the rolling update aborts.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#max_unhealthy_upgraded_instance_percent VirtualMachineScaleSet#max_unhealthy_upgraded_instance_percent}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxUnhealthyUpgradedInstancePercent", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxUnhealthyUpgradedInstancePercent
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The wait time between completing the update for all Virtual Machines in one batch and starting the next batch.</summary>
            /// <remarks>
            /// The time duration should be specified in ISO 8601 format for duration (<a href="https://en.wikipedia.org/wiki/ISO_8601#Durations">https://en.wikipedia.org/wiki/ISO_8601#Durations</a>).
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#pause_time_between_batches VirtualMachineScaleSet#pause_time_between_batches}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "pauseTimeBetweenBatches", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PauseTimeBetweenBatches
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
