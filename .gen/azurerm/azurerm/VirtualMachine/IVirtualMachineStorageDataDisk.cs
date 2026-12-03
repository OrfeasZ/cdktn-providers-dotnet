using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.VirtualMachine
{
    [JsiiInterface(nativeType: typeof(IVirtualMachineStorageDataDisk), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineStorageDataDisk")]
    public interface IVirtualMachineStorageDataDisk
    {
        /// <summary>How the data disk should be created.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#create_option VirtualMachine#create_option}
        /// </remarks>
        [JsiiProperty(name: "createOption", typeJson: "{\"primitive\":\"string\"}")]
        string CreateOption
        {
            get;
        }

        /// <summary>The logical unit number of the data disk.</summary>
        /// <remarks>
        /// This needs to be unique within all the Data Disks on the Virtual Machine.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#lun VirtualMachine#lun}
        /// </remarks>
        [JsiiProperty(name: "lun", typeJson: "{\"primitive\":\"number\"}")]
        double Lun
        {
            get;
        }

        /// <summary>The name of the Data Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#name VirtualMachine#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The caching requirements for the Data Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#caching VirtualMachine#caching}
        /// </remarks>
        [JsiiProperty(name: "caching", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Caching
        {
            get
            {
                return null;
            }
        }

        /// <summary>The size of the data disk in gigabytes.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#disk_size_gb VirtualMachine#disk_size_gb}
        /// </remarks>
        [JsiiProperty(name: "diskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? DiskSizeGb
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of an Existing Managed Disk which should be attached to this Virtual Machine.</summary>
        /// <remarks>
        /// When this field is set <c>create_option</c> must be set to <c>Attach</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#managed_disk_id VirtualMachine#managed_disk_id}
        /// </remarks>
        [JsiiProperty(name: "managedDiskId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ManagedDiskId
        {
            get
            {
                return null;
            }
        }

        /// <summary>The type of Managed Disk to create.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#managed_disk_type VirtualMachine#managed_disk_type}
        /// </remarks>
        [JsiiProperty(name: "managedDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ManagedDiskType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The URI of the VHD file backing this Unmanaged Data Disk.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#vhd_uri VirtualMachine#vhd_uri}
        /// </remarks>
        [JsiiProperty(name: "vhdUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? VhdUri
        {
            get
            {
                return null;
            }
        }

        /// <summary>Whether Write Accelerator is enabled on the disk.</summary>
        /// <remarks>
        /// This can only be enabled on <c>Premium_LRS</c> Managed Disks with no caching and <a href="https://learn.microsoft.com/azure/virtual-machines/workloads/sap/how-to-enable-write-accelerator">M-Series VMs</a>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#write_accelerator_enabled VirtualMachine#write_accelerator_enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "writeAcceleratorEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? WriteAcceleratorEnabled
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IVirtualMachineStorageDataDisk), fullyQualifiedName: "azurerm.virtualMachine.VirtualMachineStorageDataDisk")]
        internal sealed class _Proxy : DeputyBase, azurerm.VirtualMachine.IVirtualMachineStorageDataDisk
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>How the data disk should be created.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#create_option VirtualMachine#create_option}
            /// </remarks>
            [JsiiProperty(name: "createOption", typeJson: "{\"primitive\":\"string\"}")]
            public string CreateOption
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The logical unit number of the data disk.</summary>
            /// <remarks>
            /// This needs to be unique within all the Data Disks on the Virtual Machine.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#lun VirtualMachine#lun}
            /// </remarks>
            [JsiiProperty(name: "lun", typeJson: "{\"primitive\":\"number\"}")]
            public double Lun
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The name of the Data Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#name VirtualMachine#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The caching requirements for the Data Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#caching VirtualMachine#caching}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "caching", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Caching
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The size of the data disk in gigabytes.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#disk_size_gb VirtualMachine#disk_size_gb}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "diskSizeGb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? DiskSizeGb
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The ID of an Existing Managed Disk which should be attached to this Virtual Machine.</summary>
            /// <remarks>
            /// When this field is set <c>create_option</c> must be set to <c>Attach</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#managed_disk_id VirtualMachine#managed_disk_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "managedDiskId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ManagedDiskId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The type of Managed Disk to create.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#managed_disk_type VirtualMachine#managed_disk_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "managedDiskType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ManagedDiskType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The URI of the VHD file backing this Unmanaged Data Disk.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#vhd_uri VirtualMachine#vhd_uri}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "vhdUri", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? VhdUri
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Whether Write Accelerator is enabled on the disk.</summary>
            /// <remarks>
            /// This can only be enabled on <c>Premium_LRS</c> Managed Disks with no caching and <a href="https://learn.microsoft.com/azure/virtual-machines/workloads/sap/how-to-enable-write-accelerator">M-Series VMs</a>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/virtual_machine#write_accelerator_enabled VirtualMachine#write_accelerator_enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "writeAcceleratorEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? WriteAcceleratorEnabled
            {
                get => GetInstanceProperty<object?>();
            }
        }
    }
}
