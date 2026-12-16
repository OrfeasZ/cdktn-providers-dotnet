using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.JmsTaskSchedule
{
    [JsiiInterface(nativeType: typeof(IJmsTaskScheduleTaskDetailsExportDataTaskRequest), fullyQualifiedName: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequest")]
    public interface IJmsTaskScheduleTaskDetailsExportDataTaskRequest
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#display_name JmsTaskSchedule#display_name}.</summary>
        [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DisplayName
        {
            get
            {
                return null;
            }
        }

        /// <summary>export_data_filters block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_data_filters JmsTaskSchedule#export_data_filters}
        /// </remarks>
        [JsiiProperty(name: "exportDataFilters", typeJson: "{\"fqn\":\"oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters? ExportDataFilters
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_duration JmsTaskSchedule#export_duration}.</summary>
        [JsiiProperty(name: "exportDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExportDuration
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_resources JmsTaskSchedule#export_resources}.</summary>
        [JsiiProperty(name: "exportResources", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ExportResources
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#is_cross_region_acknowledged JmsTaskSchedule#is_cross_region_acknowledged}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isCrossRegionAcknowledged", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IsCrossRegionAcknowledged
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_name JmsTaskSchedule#target_bucket_name}.</summary>
        [JsiiProperty(name: "targetBucketName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TargetBucketName
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_namespace JmsTaskSchedule#target_bucket_namespace}.</summary>
        [JsiiProperty(name: "targetBucketNamespace", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TargetBucketNamespace
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_region JmsTaskSchedule#target_bucket_region}.</summary>
        [JsiiProperty(name: "targetBucketRegion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TargetBucketRegion
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IJmsTaskScheduleTaskDetailsExportDataTaskRequest), fullyQualifiedName: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequest")]
        internal sealed class _Proxy : DeputyBase, oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequest
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#display_name JmsTaskSchedule#display_name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DisplayName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>export_data_filters block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_data_filters JmsTaskSchedule#export_data_filters}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "exportDataFilters", typeJson: "{\"fqn\":\"oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters\"}", isOptional: true)]
            public oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters? ExportDataFilters
            {
                get => GetInstanceProperty<oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_duration JmsTaskSchedule#export_duration}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "exportDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExportDuration
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_resources JmsTaskSchedule#export_resources}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "exportResources", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ExportResources
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#is_cross_region_acknowledged JmsTaskSchedule#is_cross_region_acknowledged}.</summary>
            /// <remarks>
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "isCrossRegionAcknowledged", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? IsCrossRegionAcknowledged
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_name JmsTaskSchedule#target_bucket_name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "targetBucketName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TargetBucketName
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_namespace JmsTaskSchedule#target_bucket_namespace}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "targetBucketNamespace", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TargetBucketNamespace
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_region JmsTaskSchedule#target_bucket_region}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "targetBucketRegion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TargetBucketRegion
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
