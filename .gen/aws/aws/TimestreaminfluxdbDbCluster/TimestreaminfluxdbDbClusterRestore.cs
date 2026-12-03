using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.TimestreaminfluxdbDbCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "aws.timestreaminfluxdbDbCluster.TimestreaminfluxdbDbClusterRestore")]
    public class TimestreaminfluxdbDbClusterRestore : aws.TimestreaminfluxdbDbCluster.ITimestreaminfluxdbDbClusterRestore
    {
        /// <summary>The identifier of the backup to restore from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#source_db_backup_id TimestreaminfluxdbDbCluster#source_db_backup_id}
        /// </remarks>
        [JsiiProperty(name: "sourceDbBackupId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceDbBackupId
        {
            get;
            set;
        }

        /// <summary>Whether to restore to a new resource (NEW_RESOURCE, the default) or replace an existing resource (REPLACE_EXISTING).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#restore_mode TimestreaminfluxdbDbCluster#restore_mode}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "restoreMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RestoreMode
        {
            get;
            set;
        }

        /// <summary>The point in time to restore to, in RFC3339 format. Only applies to CONTINUOUS backups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#restore_to_time TimestreaminfluxdbDbCluster#restore_to_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "restoreToTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RestoreToTime
        {
            get;
            set;
        }
    }
}
