using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.OrchestratedVirtualMachineScaleSet
{
    [JsiiInterface(nativeType: typeof(IOrchestratedVirtualMachineScaleSetPriorityMix), fullyQualifiedName: "azurerm.orchestratedVirtualMachineScaleSet.OrchestratedVirtualMachineScaleSetPriorityMix")]
    public interface IOrchestratedVirtualMachineScaleSetPriorityMix
    {
        /// <summary>The base number of VMs of `Regular` priority that will be created before any VMs of priority `Spot` are created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/orchestrated_virtual_machine_scale_set#base_regular_count OrchestratedVirtualMachineScaleSet#base_regular_count}
        /// </remarks>
        [JsiiProperty(name: "baseRegularCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? BaseRegularCount
        {
            get
            {
                return null;
            }
        }

        /// <summary>The desired percentage of VM instances that are of `Regular` priority after the base count has been reached.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/orchestrated_virtual_machine_scale_set#regular_percentage_above_base OrchestratedVirtualMachineScaleSet#regular_percentage_above_base}
        /// </remarks>
        [JsiiProperty(name: "regularPercentageAboveBase", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RegularPercentageAboveBase
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IOrchestratedVirtualMachineScaleSetPriorityMix), fullyQualifiedName: "azurerm.orchestratedVirtualMachineScaleSet.OrchestratedVirtualMachineScaleSetPriorityMix")]
        internal sealed class _Proxy : DeputyBase, azurerm.OrchestratedVirtualMachineScaleSet.IOrchestratedVirtualMachineScaleSetPriorityMix
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The base number of VMs of `Regular` priority that will be created before any VMs of priority `Spot` are created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/orchestrated_virtual_machine_scale_set#base_regular_count OrchestratedVirtualMachineScaleSet#base_regular_count}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "baseRegularCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? BaseRegularCount
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The desired percentage of VM instances that are of `Regular` priority after the base count has been reached.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/orchestrated_virtual_machine_scale_set#regular_percentage_above_base OrchestratedVirtualMachineScaleSet#regular_percentage_above_base}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "regularPercentageAboveBase", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RegularPercentageAboveBase
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
