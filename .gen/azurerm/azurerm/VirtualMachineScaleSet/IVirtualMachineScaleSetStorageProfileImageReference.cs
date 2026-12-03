using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachineScaleSet
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineScaleSetStorageProfileImageReference), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetStorageProfileImageReference")]
    public interface IVirtualMachineScaleSetStorageProfileImageReference
    {
        /// <summary>The ID of the (custom) image to use to create the Virtual Machine Scale Set, as in the [example below](#example-of-storage_profile_image_reference-with-id).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#id VirtualMachineScaleSet#id}
        ///
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Id
        {
            get
            {
                return null;
            }
        }

        /// <summary>The offer of the image used to create the Virtual Machines.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#offer VirtualMachineScaleSet#offer}
        /// </remarks>
        [JsiiProperty(name: "offer", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Offer
        {
            get
            {
                return null;
            }
        }

        /// <summary>The publisher of the image used to create the Virtual Machines.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#publisher VirtualMachineScaleSet#publisher}
        /// </remarks>
        [JsiiProperty(name: "publisher", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Publisher
        {
            get
            {
                return null;
            }
        }

        /// <summary>The SKU of the image used to create the Virtual Machines.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#sku VirtualMachineScaleSet#sku}
        /// </remarks>
        [JsiiProperty(name: "sku", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Sku
        {
            get
            {
                return null;
            }
        }

        /// <summary>The version of the image used to create the Virtual Machines.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#version VirtualMachineScaleSet#version}
        /// </remarks>
        [JsiiProperty(name: "version", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Version
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineScaleSetStorageProfileImageReference), fullyQualifiedName: "azurerm.virtualMachineScaleSet.VirtualMachineScaleSetStorageProfileImageReference")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachineScaleSet.IVirtualMachineScaleSetStorageProfileImageReference
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The ID of the (custom) image to use to create the Virtual Machine Scale Set, as in the [example below](#example-of-storage_profile_image_reference-with-id).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#id VirtualMachineScaleSet#id}
            ///
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Id
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The offer of the image used to create the Virtual Machines.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#offer VirtualMachineScaleSet#offer}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "offer", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Offer
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The publisher of the image used to create the Virtual Machines.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#publisher VirtualMachineScaleSet#publisher}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "publisher", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Publisher
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The SKU of the image used to create the Virtual Machines.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#sku VirtualMachineScaleSet#sku}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sku", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Sku
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The version of the image used to create the Virtual Machines.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine_scale_set#version VirtualMachineScaleSet#version}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "version", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Version
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
