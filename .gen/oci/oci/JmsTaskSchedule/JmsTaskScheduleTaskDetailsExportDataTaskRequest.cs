using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.JmsTaskSchedule
{
    [JsiiByValue(fqn: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequest")]
    public class JmsTaskScheduleTaskDetailsExportDataTaskRequest : oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequest
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#display_name JmsTaskSchedule#display_name}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "displayName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DisplayName
        {
            get;
            set;
        }

        /// <summary>export_data_filters block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_data_filters JmsTaskSchedule#export_data_filters}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "exportDataFilters", typeJson: "{\"fqn\":\"oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters\"}", isOptional: true)]
        public oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters? ExportDataFilters
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_duration JmsTaskSchedule#export_duration}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "exportDuration", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ExportDuration
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#export_resources JmsTaskSchedule#export_resources}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "exportResources", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ExportResources
        {
            get;
            set;
        }

        private object? _isCrossRegionAcknowledged;

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#is_cross_region_acknowledged JmsTaskSchedule#is_cross_region_acknowledged}.</summary>
        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "isCrossRegionAcknowledged", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public object? IsCrossRegionAcknowledged
        {
            get => _isCrossRegionAcknowledged;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _isCrossRegionAcknowledged = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_name JmsTaskSchedule#target_bucket_name}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "targetBucketName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TargetBucketName
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_namespace JmsTaskSchedule#target_bucket_namespace}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "targetBucketNamespace", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TargetBucketNamespace
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#target_bucket_region JmsTaskSchedule#target_bucket_region}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "targetBucketRegion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TargetBucketRegion
        {
            get;
            set;
        }
    }
}
