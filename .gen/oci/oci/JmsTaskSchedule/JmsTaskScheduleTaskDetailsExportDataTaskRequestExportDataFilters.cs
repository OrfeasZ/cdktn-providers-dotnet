using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.JmsTaskSchedule
{
    [JsiiByValue(fqn: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters")]
    public class JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters : oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_labels JmsTaskSchedule#application_labels}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "applicationLabels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicationLabels
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_contains JmsTaskSchedule#application_name_contains}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "applicationNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicationNameContains
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_equal_to JmsTaskSchedule#application_name_equal_to}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "applicationNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ApplicationNameEqualTo
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_greater_than JmsTaskSchedule#cvss_score_greater_than}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "cvssScoreGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? CvssScoreGreaterThan
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_less_than JmsTaskSchedule#cvss_score_less_than}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "cvssScoreLessThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? CvssScoreLessThan
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_major_versions JmsTaskSchedule#java_major_versions}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "javaMajorVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? JavaMajorVersions
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_vendors JmsTaskSchedule#java_vendors}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "javaVendors", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? JavaVendors
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_versions JmsTaskSchedule#java_versions}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "javaVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? JavaVersions
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_contains JmsTaskSchedule#library_name_contains}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "libraryNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? LibraryNameContains
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_equal_to JmsTaskSchedule#library_name_equal_to}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "libraryNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? LibraryNameEqualTo
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#security_statuses JmsTaskSchedule#security_statuses}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "securityStatuses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? SecurityStatuses
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_contains JmsTaskSchedule#vulnerability_key_contains}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "vulnerabilityKeyContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? VulnerabilityKeyContains
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_equal_to JmsTaskSchedule#vulnerability_key_equal_to}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "vulnerabilityKeyEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? VulnerabilityKeyEqualTo
        {
            get;
            set;
        }
    }
}
