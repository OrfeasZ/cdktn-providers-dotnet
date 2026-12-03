using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineStorageConfigurationDataSettings")]
    public class MssqlVirtualMachineStorageConfigurationDataSettings : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineStorageConfigurationDataSettings
    {
        /// <summary>The SQL Server default path.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#default_file_path MssqlVirtualMachine#default_file_path}
        /// </remarks>
        [JsiiProperty(name: "defaultFilePath", typeJson: "{\"primitive\":\"string\"}")]
        public string DefaultFilePath
        {
            get;
            set;
        }

        /// <summary>A list of Logical Unit Numbers for the disks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#luns MssqlVirtualMachine#luns}
        /// </remarks>
        [JsiiProperty(name: "luns", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"number\"},\"kind\":\"array\"}}")]
        public double[] Luns
        {
            get;
            set;
        }
    }
}
