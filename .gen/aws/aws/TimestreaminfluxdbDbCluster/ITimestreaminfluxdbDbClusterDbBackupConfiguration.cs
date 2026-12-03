using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.TimestreaminfluxdbDbCluster
{
    [JsiiInterface(nativeType: typeof(ITimestreaminfluxdbDbClusterDbBackupConfiguration), fullyQualifiedName: "aws.timestreaminfluxdbDbCluster.TimestreaminfluxdbDbClusterDbBackupConfiguration")]
    public interface ITimestreaminfluxdbDbClusterDbBackupConfiguration
    {
        /// <summary>Whether this automated backup configuration is enabled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#enabled TimestreaminfluxdbDbCluster#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        /// <summary>The number of days to retain automated backups. Valid values are 1 to 365.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#retention_days TimestreaminfluxdbDbCluster#retention_days}
        /// </remarks>
        [JsiiProperty(name: "retentionDays", typeJson: "{\"primitive\":\"number\"}")]
        double RetentionDays
        {
            get;
        }

        /// <summary>The automated backup schedule type. Valid values are HOURLY, DAILY, WEEKLY, MONTHLY, CUSTOM_SCHEDULE, and CONTINUOUS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#type TimestreaminfluxdbDbCluster#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        /// <summary>A cron expression defining the backup schedule. Required when type is CUSTOM_SCHEDULE.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#custom_schedule TimestreaminfluxdbDbCluster#custom_schedule}
        /// </remarks>
        [JsiiProperty(name: "customSchedule", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? CustomSchedule
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ITimestreaminfluxdbDbClusterDbBackupConfiguration), fullyQualifiedName: "aws.timestreaminfluxdbDbCluster.TimestreaminfluxdbDbClusterDbBackupConfiguration")]
        internal sealed class _Proxy : DeputyBase, aws.TimestreaminfluxdbDbCluster.ITimestreaminfluxdbDbClusterDbBackupConfiguration
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether this automated backup configuration is enabled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#enabled TimestreaminfluxdbDbCluster#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The number of days to retain automated backups. Valid values are 1 to 365.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#retention_days TimestreaminfluxdbDbCluster#retention_days}
            /// </remarks>
            [JsiiProperty(name: "retentionDays", typeJson: "{\"primitive\":\"number\"}")]
            public double RetentionDays
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The automated backup schedule type. Valid values are HOURLY, DAILY, WEEKLY, MONTHLY, CUSTOM_SCHEDULE, and CONTINUOUS.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#type TimestreaminfluxdbDbCluster#type}
            /// </remarks>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>A cron expression defining the backup schedule. Required when type is CUSTOM_SCHEDULE.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/timestreaminfluxdb_db_cluster#custom_schedule TimestreaminfluxdbDbCluster#custom_schedule}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "customSchedule", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? CustomSchedule
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
