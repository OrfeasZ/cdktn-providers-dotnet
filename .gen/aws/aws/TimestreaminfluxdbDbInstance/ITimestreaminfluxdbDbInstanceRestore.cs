using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.TimestreaminfluxdbDbInstance
{
    [JsiiInterface(nativeType: typeof(ITimestreaminfluxdbDbInstanceRestore), fullyQualifiedName: "aws.timestreaminfluxdbDbInstance.TimestreaminfluxdbDbInstanceRestore")]
    public interface ITimestreaminfluxdbDbInstanceRestore
    {
        /// <summary>The identifier of the backup to restore from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#source_db_backup_id TimestreaminfluxdbDbInstance#source_db_backup_id}
        /// </remarks>
        [JsiiProperty(name: "sourceDbBackupId", typeJson: "{\"primitive\":\"string\"}")]
        string SourceDbBackupId
        {
            get;
        }

        /// <summary>Whether to restore to a new resource (NEW_RESOURCE, the default) or replace an existing resource (REPLACE_EXISTING).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#restore_mode TimestreaminfluxdbDbInstance#restore_mode}
        /// </remarks>
        [JsiiProperty(name: "restoreMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RestoreMode
        {
            get
            {
                return null;
            }
        }

        /// <summary>The point in time to restore to, in RFC3339 format. Only applies to CONTINUOUS backups.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#restore_to_time TimestreaminfluxdbDbInstance#restore_to_time}
        /// </remarks>
        [JsiiProperty(name: "restoreToTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RestoreToTime
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ITimestreaminfluxdbDbInstanceRestore), fullyQualifiedName: "aws.timestreaminfluxdbDbInstance.TimestreaminfluxdbDbInstanceRestore")]
        internal sealed class _Proxy : DeputyBase, aws.TimestreaminfluxdbDbInstance.ITimestreaminfluxdbDbInstanceRestore
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The identifier of the backup to restore from.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#source_db_backup_id TimestreaminfluxdbDbInstance#source_db_backup_id}
            /// </remarks>
            [JsiiProperty(name: "sourceDbBackupId", typeJson: "{\"primitive\":\"string\"}")]
            public string SourceDbBackupId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether to restore to a new resource (NEW_RESOURCE, the default) or replace an existing resource (REPLACE_EXISTING).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#restore_mode TimestreaminfluxdbDbInstance#restore_mode}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "restoreMode", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RestoreMode
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The point in time to restore to, in RFC3339 format. Only applies to CONTINUOUS backups.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_instance#restore_to_time TimestreaminfluxdbDbInstance#restore_to_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "restoreToTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RestoreToTime
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
