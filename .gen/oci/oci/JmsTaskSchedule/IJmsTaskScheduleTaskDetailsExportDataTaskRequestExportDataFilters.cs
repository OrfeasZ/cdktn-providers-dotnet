using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.JmsTaskSchedule
{
    [JsiiInterface(nativeType: typeof(IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters), fullyQualifiedName: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters")]
    public interface IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_labels JmsTaskSchedule#application_labels}.</summary>
        [JsiiProperty(name: "applicationLabels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicationLabels
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_contains JmsTaskSchedule#application_name_contains}.</summary>
        [JsiiProperty(name: "applicationNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicationNameContains
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_equal_to JmsTaskSchedule#application_name_equal_to}.</summary>
        [JsiiProperty(name: "applicationNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicationNameEqualTo
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_greater_than JmsTaskSchedule#cvss_score_greater_than}.</summary>
        [JsiiProperty(name: "cvssScoreGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? CvssScoreGreaterThan
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_less_than JmsTaskSchedule#cvss_score_less_than}.</summary>
        [JsiiProperty(name: "cvssScoreLessThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? CvssScoreLessThan
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_major_versions JmsTaskSchedule#java_major_versions}.</summary>
        [JsiiProperty(name: "javaMajorVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? JavaMajorVersions
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_vendors JmsTaskSchedule#java_vendors}.</summary>
        [JsiiProperty(name: "javaVendors", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? JavaVendors
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_versions JmsTaskSchedule#java_versions}.</summary>
        [JsiiProperty(name: "javaVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? JavaVersions
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_contains JmsTaskSchedule#library_name_contains}.</summary>
        [JsiiProperty(name: "libraryNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? LibraryNameContains
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_equal_to JmsTaskSchedule#library_name_equal_to}.</summary>
        [JsiiProperty(name: "libraryNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? LibraryNameEqualTo
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#security_statuses JmsTaskSchedule#security_statuses}.</summary>
        [JsiiProperty(name: "securityStatuses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? SecurityStatuses
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_contains JmsTaskSchedule#vulnerability_key_contains}.</summary>
        [JsiiProperty(name: "vulnerabilityKeyContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? VulnerabilityKeyContains
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_equal_to JmsTaskSchedule#vulnerability_key_equal_to}.</summary>
        [JsiiProperty(name: "vulnerabilityKeyEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? VulnerabilityKeyEqualTo
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters), fullyQualifiedName: "oci.jmsTaskSchedule.JmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters")]
        internal sealed class _Proxy : DeputyBase, oci.JmsTaskSchedule.IJmsTaskScheduleTaskDetailsExportDataTaskRequestExportDataFilters
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_labels JmsTaskSchedule#application_labels}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "applicationLabels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicationLabels
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_contains JmsTaskSchedule#application_name_contains}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "applicationNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicationNameContains
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#application_name_equal_to JmsTaskSchedule#application_name_equal_to}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "applicationNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicationNameEqualTo
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_greater_than JmsTaskSchedule#cvss_score_greater_than}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "cvssScoreGreaterThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? CvssScoreGreaterThan
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#cvss_score_less_than JmsTaskSchedule#cvss_score_less_than}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "cvssScoreLessThan", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? CvssScoreLessThan
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_major_versions JmsTaskSchedule#java_major_versions}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "javaMajorVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? JavaMajorVersions
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_vendors JmsTaskSchedule#java_vendors}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "javaVendors", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? JavaVendors
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#java_versions JmsTaskSchedule#java_versions}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "javaVersions", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? JavaVersions
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_contains JmsTaskSchedule#library_name_contains}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "libraryNameContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? LibraryNameContains
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#library_name_equal_to JmsTaskSchedule#library_name_equal_to}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "libraryNameEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? LibraryNameEqualTo
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#security_statuses JmsTaskSchedule#security_statuses}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "securityStatuses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? SecurityStatuses
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_contains JmsTaskSchedule#vulnerability_key_contains}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "vulnerabilityKeyContains", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? VulnerabilityKeyContains
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/10.0.0/docs/resources/jms_task_schedule#vulnerability_key_equal_to JmsTaskSchedule#vulnerability_key_equal_to}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "vulnerabilityKeyEqualTo", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? VulnerabilityKeyEqualTo
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
