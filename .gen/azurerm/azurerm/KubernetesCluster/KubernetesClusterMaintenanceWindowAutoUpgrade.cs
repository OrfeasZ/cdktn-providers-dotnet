using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesCluster
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.kubernetesCluster.KubernetesClusterMaintenanceWindowAutoUpgrade")]
    public class KubernetesClusterMaintenanceWindowAutoUpgrade : azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAutoUpgrade
    {
        /// <summary>The duration of the window for maintenance to run in hours.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#duration KubernetesCluster#duration}
        /// </remarks>
        [JsiiProperty(name: "duration", typeJson: "{\"primitive\":\"number\"}")]
        public double Duration
        {
            get;
            set;
        }

        /// <summary>Frequency of maintenance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#frequency KubernetesCluster#frequency}
        /// </remarks>
        [JsiiProperty(name: "frequency", typeJson: "{\"primitive\":\"string\"}")]
        public string Frequency
        {
            get;
            set;
        }

        /// <summary>The interval for maintenance runs. Depending on the frequency this interval is week or month based.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#interval KubernetesCluster#interval}
        /// </remarks>
        [JsiiProperty(name: "interval", typeJson: "{\"primitive\":\"number\"}")]
        public double Interval
        {
            get;
            set;
        }

        /// <summary>The day of the month for the maintenance run.</summary>
        /// <remarks>
        /// Required in combination with AbsoluteMonthly frequency. Value between 0 and 31 (inclusive).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#day_of_month KubernetesCluster#day_of_month}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dayOfMonth", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? DayOfMonth
        {
            get;
            set;
        }

        /// <summary>The day of the week for the maintenance run. Required in combination with weekly frequency.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#day_of_week KubernetesCluster#day_of_week}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dayOfWeek", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DayOfWeek
        {
            get;
            set;
        }

        private object? _notAllowed;

        /// <summary>not_allowed block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#not_allowed KubernetesCluster#not_allowed}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAutoUpgradeNotAllowed" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "notAllowed", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.kubernetesCluster.KubernetesClusterMaintenanceWindowAutoUpgradeNotAllowed\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? NotAllowed
        {
            get => _notAllowed;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAutoUpgradeNotAllowed[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.KubernetesCluster.IKubernetesClusterMaintenanceWindowAutoUpgradeNotAllowed).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _notAllowed = value;
            }
        }

        /// <summary>The date on which the maintenance window begins to take effect.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#start_date KubernetesCluster#start_date}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startDate", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StartDate
        {
            get;
            set;
        }

        /// <summary>The time for maintenance to begin, based on the timezone determined by `utc_offset`. Format is `HH:mm`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#start_time KubernetesCluster#start_time}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? StartTime
        {
            get;
            set;
        }

        /// <summary>Used to determine the timezone for cluster maintenance.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#utc_offset KubernetesCluster#utc_offset}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "utcOffset", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? UtcOffset
        {
            get;
            set;
        }

        /// <summary>The instance of the allowed days specified in `day_of_week` on which the maintenance occurs.</summary>
        /// <remarks>
        /// Required in combination with relative monthly frequency.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_cluster#week_index KubernetesCluster#week_index}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "weekIndex", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? WeekIndex
        {
            get;
            set;
        }
    }
}
