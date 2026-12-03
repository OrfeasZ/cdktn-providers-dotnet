using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlVirtualMachine
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlVirtualMachine.MssqlVirtualMachineWsfcDomainCredential")]
    public class MssqlVirtualMachineWsfcDomainCredential : azurerm.MssqlVirtualMachine.IMssqlVirtualMachineWsfcDomainCredential
    {
        /// <summary>The account password used for creating cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#cluster_bootstrap_account_password MssqlVirtualMachine#cluster_bootstrap_account_password}
        /// </remarks>
        [JsiiProperty(name: "clusterBootstrapAccountPassword", typeJson: "{\"primitive\":\"string\"}")]
        public string ClusterBootstrapAccountPassword
        {
            get;
            set;
        }

        /// <summary>The account password used for operating cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#cluster_operator_account_password MssqlVirtualMachine#cluster_operator_account_password}
        /// </remarks>
        [JsiiProperty(name: "clusterOperatorAccountPassword", typeJson: "{\"primitive\":\"string\"}")]
        public string ClusterOperatorAccountPassword
        {
            get;
            set;
        }

        /// <summary>The account password under which SQL service will run on all participating SQL Virtual Machines in the cluster.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_virtual_machine#sql_service_account_password MssqlVirtualMachine#sql_service_account_password}
        /// </remarks>
        [JsiiProperty(name: "sqlServiceAccountPassword", typeJson: "{\"primitive\":\"string\"}")]
        public string SqlServiceAccountPassword
        {
            get;
            set;
        }
    }
}
