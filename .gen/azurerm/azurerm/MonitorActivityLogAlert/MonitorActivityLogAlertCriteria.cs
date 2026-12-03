using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorActivityLogAlert
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorActivityLogAlert.MonitorActivityLogAlertCriteria")]
    public class MonitorActivityLogAlertCriteria : azurerm.MonitorActivityLogAlert.IMonitorActivityLogAlertCriteria
    {
        /// <summary>The category of the operation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#category MonitorActivityLogAlert#category}
        /// </remarks>
        [JsiiProperty(name: "category", typeJson: "{\"primitive\":\"string\"}")]
        public string Category
        {
            get;
            set;
        }

        /// <summary>The email address or Azure Active Directory identifier of the user who performed the operation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#caller MonitorActivityLogAlert#caller}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "caller", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Caller
        {
            get;
            set;
        }

        /// <summary>The severity level of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#level MonitorActivityLogAlert#level}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "level", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Level
        {
            get;
            set;
        }

        /// <summary>A list of severity level of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#levels MonitorActivityLogAlert#levels}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "levels", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Levels
        {
            get;
            set;
        }

        /// <summary>The Resource Manager Role-Based Access Control operation name. Supported operation should be of the form: `&lt;resourceProvider&gt;/&lt;resourceType&gt;/&lt;operation&gt;`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#operation_name MonitorActivityLogAlert#operation_name}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "operationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? OperationName
        {
            get;
            set;
        }

        /// <summary>The recommendation category of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#recommendation_category MonitorActivityLogAlert#recommendation_category}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recommendationCategory", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecommendationCategory
        {
            get;
            set;
        }

        /// <summary>The recommendation impact of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#recommendation_impact MonitorActivityLogAlert#recommendation_impact}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recommendationImpact", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecommendationImpact
        {
            get;
            set;
        }

        /// <summary>The recommendation type of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#recommendation_type MonitorActivityLogAlert#recommendation_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "recommendationType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RecommendationType
        {
            get;
            set;
        }

        /// <summary>The name of Resource Group monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_group MonitorActivityLogAlert#resource_group}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceGroup", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ResourceGroup
        {
            get;
            set;
        }

        /// <summary>A list of names of Resource Groups monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_groups MonitorActivityLogAlert#resource_groups}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceGroups", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ResourceGroups
        {
            get;
            set;
        }

        /// <summary>resource_health block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_health MonitorActivityLogAlert#resource_health}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceHealth", typeJson: "{\"fqn\":\"azurerm.monitorActivityLogAlert.MonitorActivityLogAlertCriteriaResourceHealth\"}", isOptional: true)]
        public azurerm.MonitorActivityLogAlert.IMonitorActivityLogAlertCriteriaResourceHealth? ResourceHealth
        {
            get;
            set;
        }

        /// <summary>The specific resource monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_id MonitorActivityLogAlert#resource_id}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ResourceId
        {
            get;
            set;
        }

        /// <summary>A list of specific resources monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_ids MonitorActivityLogAlert#resource_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ResourceIds
        {
            get;
            set;
        }

        /// <summary>The name of the Resource Provider monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_provider MonitorActivityLogAlert#resource_provider}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ResourceProvider
        {
            get;
            set;
        }

        /// <summary>A list of names of Resource Providers monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_providers MonitorActivityLogAlert#resource_providers}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceProviders", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ResourceProviders
        {
            get;
            set;
        }

        /// <summary>The resource type monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_type MonitorActivityLogAlert#resource_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ResourceType
        {
            get;
            set;
        }

        /// <summary>A list of resource types monitored by the activity log alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#resource_types MonitorActivityLogAlert#resource_types}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resourceTypes", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ResourceTypes
        {
            get;
            set;
        }

        /// <summary>service_health block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#service_health MonitorActivityLogAlert#service_health}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "serviceHealth", typeJson: "{\"fqn\":\"azurerm.monitorActivityLogAlert.MonitorActivityLogAlertCriteriaServiceHealth\"}", isOptional: true)]
        public azurerm.MonitorActivityLogAlert.IMonitorActivityLogAlertCriteriaServiceHealth? ServiceHealth
        {
            get;
            set;
        }

        /// <summary>The status of the event. For example, `Started`, `Failed`, or `Succeeded`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#status MonitorActivityLogAlert#status}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "status", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Status
        {
            get;
            set;
        }

        /// <summary>A list of status of the event. For example, `Started`, `Failed`, or `Succeeded`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#statuses MonitorActivityLogAlert#statuses}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "statuses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Statuses
        {
            get;
            set;
        }

        /// <summary>The sub status of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#sub_status MonitorActivityLogAlert#sub_status}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subStatus", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SubStatus
        {
            get;
            set;
        }

        /// <summary>A list of sub status of the event.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_activity_log_alert#sub_statuses MonitorActivityLogAlert#sub_statuses}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subStatuses", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? SubStatuses
        {
            get;
            set;
        }
    }
}
