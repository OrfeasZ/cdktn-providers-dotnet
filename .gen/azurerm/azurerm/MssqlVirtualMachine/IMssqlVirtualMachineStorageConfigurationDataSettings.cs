using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    [JsiiInterface(nativeType: typeof(IMssqlVirtualMachineStorageConfigurationDataSettings), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineStorageConfigurationDataSettings")]
    public interface IMssqlVirtualMachineStorageConfigurationDataSettings
    {
        /// <summary>The SQL Server default path.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#default_file_path MssqlVirtualMachine#default_file_path}
        /// </remarks>
        [JsiiProperty(name: "defaultFilePath", typeJson: "{\"primitive\":\"string\"}")]
        string DefaultFilePath
        {
            get;
        }

        /// <summary>A list of Logical Unit Numbers for the disks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#luns MssqlVirtualMachine#luns}
        /// </remarks>
        [JsiiProperty(name: "luns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        double[] Luns
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IMssqlVirtualMachineStorageConfigurationDataSettings), fullyQualifiedName: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineStorageConfigurationDataSettings")]
        internal sealed class _Proxy : DeputyBase, azurerm.MssqlVirtualMachine.IMssqlVirtualMachineStorageConfigurationDataSettings
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The SQL Server default path.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#default_file_path MssqlVirtualMachine#default_file_path}
            /// </remarks>
            [JsiiProperty(name: "defaultFilePath", typeJson: "{\"primitive\":\"string\"}")]
            public string DefaultFilePath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A list of Logical Unit Numbers for the disks.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#luns MssqlVirtualMachine#luns}
            /// </remarks>
            [JsiiProperty(name: "luns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
            public double[] Luns
            {
                get => GetInstanceProperty<double[]>()!;
            }
        }
    }
}
