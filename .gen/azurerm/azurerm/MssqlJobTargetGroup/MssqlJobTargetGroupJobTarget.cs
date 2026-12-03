using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MssqlJobTargetGroup
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.mssqlJobTargetGroup.MssqlJobTargetGroupJobTarget")]
    public class MssqlJobTargetGroupJobTarget : azurerm.MssqlJobTargetGroup.IMssqlJobTargetGroupJobTarget
    {
        /// <summary>The name of the MS SQL Server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_job_target_group#server_name MssqlJobTargetGroup#server_name}
        /// </remarks>
        [JsiiProperty(name: "serverName", typeJson: "{\"primitive\":\"string\"}")]
        public string ServerName
        {
            get;
            set;
        }

        /// <summary>The name of the MS SQL Database.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_job_target_group#database_name MssqlJobTargetGroup#database_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "databaseName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DatabaseName
        {
            get;
            set;
        }

        /// <summary>The name of the MS SQL Elastic Pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_job_target_group#elastic_pool_name MssqlJobTargetGroup#elastic_pool_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "elasticPoolName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ElasticPoolName
        {
            get;
            set;
        }

        /// <summary>The ID of the job credential to use during execution of jobs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_job_target_group#job_credential_id MssqlJobTargetGroup#job_credential_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "jobCredentialId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? JobCredentialId
        {
            get;
            set;
        }

        /// <summary>The membership type for this job target.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/mssql_job_target_group#membership_type MssqlJobTargetGroup#membership_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "membershipType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? MembershipType
        {
            get;
            set;
        }
    }
}
