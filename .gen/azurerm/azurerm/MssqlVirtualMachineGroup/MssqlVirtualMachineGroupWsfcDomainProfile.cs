using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachineGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachineGroup.MssqlVirtualMachineGroupWsfcDomainProfile")]
    public class MssqlVirtualMachineGroupWsfcDomainProfile : azurerm.MssqlVirtualMachineGroup.IMssqlVirtualMachineGroupWsfcDomainProfile
    {
        /// <summary>The subnet type of the SQL Virtual Machine cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#cluster_subnet_type MssqlVirtualMachineGroup#cluster_subnet_type}
        /// </remarks>
        [JsiiProperty(name: "clusterSubnetType", typeJson: "{\"primitive\":\"string\"}")]
        public string ClusterSubnetType
        {
            get;
            set;
        }

        /// <summary>The fully qualified name of the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#fqdn MssqlVirtualMachineGroup#fqdn}
        /// </remarks>
        [JsiiProperty(name: "fqdn", typeJson: "{\"primitive\":\"string\"}")]
        public string Fqdn
        {
            get;
            set;
        }

        /// <summary>The account name used for creating cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#cluster_bootstrap_account_name MssqlVirtualMachineGroup#cluster_bootstrap_account_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "clusterBootstrapAccountName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ClusterBootstrapAccountName
        {
            get;
            set;
        }

        /// <summary>The account name used for operating cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#cluster_operator_account_name MssqlVirtualMachineGroup#cluster_operator_account_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "clusterOperatorAccountName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ClusterOperatorAccountName
        {
            get;
            set;
        }

        /// <summary>The organizational Unit path in which the nodes and cluster will be present.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#organizational_unit_path MssqlVirtualMachineGroup#organizational_unit_path}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "organizationalUnitPath", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? OrganizationalUnitPath
        {
            get;
            set;
        }

        /// <summary>The account name under which SQL service will run on all participating SQL Virtual Machines in the cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#sql_service_account_name MssqlVirtualMachineGroup#sql_service_account_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sqlServiceAccountName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SqlServiceAccountName
        {
            get;
            set;
        }

        /// <summary>The primary key of the Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#storage_account_primary_key MssqlVirtualMachineGroup#storage_account_primary_key}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountPrimaryKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountPrimaryKey
        {
            get;
            set;
        }

        /// <summary>The SAS URL to the Storage Container of the witness Storage Account.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine_group#storage_account_url MssqlVirtualMachineGroup#storage_account_url}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "storageAccountUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StorageAccountUrl
        {
            get;
            set;
        }
    }
}
