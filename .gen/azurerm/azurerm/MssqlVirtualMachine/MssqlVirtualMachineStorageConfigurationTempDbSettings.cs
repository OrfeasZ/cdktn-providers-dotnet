using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineStorageConfigurationTempDbSettings")]
    public class MssqlVirtualMachineStorageConfigurationTempDbSettings : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineStorageConfigurationTempDbSettings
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

        /// <summary>The SQL Server default file count.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#data_file_count MssqlVirtualMachine#data_file_count}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dataFileCount", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DataFileCount
        {
            get;
            set;
        }

        /// <summary>The SQL Server default file size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#data_file_growth_in_mb MssqlVirtualMachine#data_file_growth_in_mb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dataFileGrowthInMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DataFileGrowthInMb
        {
            get;
            set;
        }

        /// <summary>The SQL Server default file size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#data_file_size_mb MssqlVirtualMachine#data_file_size_mb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dataFileSizeMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DataFileSizeMb
        {
            get;
            set;
        }

        /// <summary>The SQL Server default file size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#log_file_growth_mb MssqlVirtualMachine#log_file_growth_mb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logFileGrowthMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? LogFileGrowthMb
        {
            get;
            set;
        }

        /// <summary>The SQL Server default file size.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#log_file_size_mb MssqlVirtualMachine#log_file_size_mb}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "logFileSizeMb", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? LogFileSizeMb
        {
            get;
            set;
        }
    }
}
