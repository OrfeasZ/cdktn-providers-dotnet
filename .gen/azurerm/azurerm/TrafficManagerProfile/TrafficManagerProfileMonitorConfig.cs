using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.TrafficManagerProfile
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.trafficManagerProfile.TrafficManagerProfileMonitorConfig")]
    public class TrafficManagerProfileMonitorConfig : azurerm.TrafficManagerProfile.ITrafficManagerProfileMonitorConfig
    {
        /// <summary>The port number used by the monitoring checks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#port TrafficManagerProfile#port}
        /// </remarks>
        [JsiiProperty(name: "port", typeJson: "{\"primitive\":\"number\"}")]
        public double Port
        {
            get;
            set;
        }

        /// <summary>The protocol used by the monitoring checks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#protocol TrafficManagerProfile#protocol}
        /// </remarks>
        [JsiiProperty(name: "protocol", typeJson: "{\"primitive\":\"string\"}")]
        public string Protocol
        {
            get;
            set;
        }

        private object? _customHeader;

        /// <summary>custom_header block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#custom_header TrafficManagerProfile#custom_header}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.TrafficManagerProfile.ITrafficManagerProfileMonitorConfigCustomHeader" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "customHeader", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.trafficManagerProfile.TrafficManagerProfileMonitorConfigCustomHeader\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? CustomHeader
        {
            get => _customHeader;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.TrafficManagerProfile.ITrafficManagerProfileMonitorConfigCustomHeader[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.TrafficManagerProfile.ITrafficManagerProfileMonitorConfigCustomHeader).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _customHeader = value;
            }
        }

        /// <summary>A list of status code ranges in the format of `100-101`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#expected_status_code_ranges TrafficManagerProfile#expected_status_code_ranges}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "expectedStatusCodeRanges", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? ExpectedStatusCodeRanges
        {
            get;
            set;
        }

        /// <summary>The interval used to check the endpoint health from a Traffic Manager probing agent.</summary>
        /// <remarks>
        /// You can specify two values here: <c>30</c> (normal probing) and <c>10</c> (fast probing).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#interval_in_seconds TrafficManagerProfile#interval_in_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "intervalInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? IntervalInSeconds
        {
            get;
            set;
        }

        /// <summary>The path used by the monitoring checks.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#path TrafficManagerProfile#path}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "path", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Path
        {
            get;
            set;
        }

        /// <summary>The amount of time the Traffic Manager probing agent should wait before considering that check a failure when a health check probe is sent to the endpoint.</summary>
        /// <remarks>
        /// If <c>interval_in_seconds</c> is set to <c>30</c>, then <c>timeout_in_seconds</c> can be between <c>5</c> and <c>10</c>. If <c>interval_in_seconds</c> is set to <c>10</c>, then valid values are between <c>5</c> and <c>9</c> and <c>timeout_in_seconds</c> is required.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#timeout_in_seconds TrafficManagerProfile#timeout_in_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TimeoutInSeconds
        {
            get;
            set;
        }

        /// <summary>The number of failures a Traffic Manager probing agent tolerates before marking that endpoint as unhealthy.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/traffic_manager_profile#tolerated_number_of_failures TrafficManagerProfile#tolerated_number_of_failures}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "toleratedNumberOfFailures", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? ToleratedNumberOfFailures
        {
            get;
            set;
        }
    }
}
