using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.MonitorScheduledQueryRulesAlertV2
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.monitorScheduledQueryRulesAlertV2.MonitorScheduledQueryRulesAlertV2CriteriaFailingPeriods")]
    public class MonitorScheduledQueryRulesAlertV2CriteriaFailingPeriods : azurerm.MonitorScheduledQueryRulesAlertV2.IMonitorScheduledQueryRulesAlertV2CriteriaFailingPeriods
    {
        /// <summary>The number of violations to trigger an alert.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_scheduled_query_rules_alert_v2#minimum_failing_periods_to_trigger_alert MonitorScheduledQueryRulesAlertV2#minimum_failing_periods_to_trigger_alert}
        /// </remarks>
        [JsiiProperty(name: "minimumFailingPeriodsToTriggerAlert", typeJson: "{\"primitive\":\"number\"}")]
        public double MinimumFailingPeriodsToTriggerAlert
        {
            get;
            set;
        }

        /// <summary>The number of aggregated look-back points.</summary>
        /// <remarks>
        /// The look-back time window is calculated based on the aggregation granularity <c>window_duration</c> and the selected number of aggregated points.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/monitor_scheduled_query_rules_alert_v2#number_of_evaluation_periods MonitorScheduledQueryRulesAlertV2#number_of_evaluation_periods}
        /// </remarks>
        [JsiiProperty(name: "numberOfEvaluationPeriods", typeJson: "{\"primitive\":\"number\"}")]
        public double NumberOfEvaluationPeriods
        {
            get;
            set;
        }
    }
}
