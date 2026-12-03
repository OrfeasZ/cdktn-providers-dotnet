using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerGroup
{
    [JsiiByValue(fqn: "azurerm.containerGroup.ContainerGroupContainerReadinessProbe")]
    public class ContainerGroupContainerReadinessProbe : azurerm.ContainerGroup.IContainerGroupContainerReadinessProbe
    {
        /// <summary>Commands to be run to validate container readiness.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#exec ContainerGroup#exec}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "exec", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? Exec
        {
            get;
            set;
        }

        /// <summary>How many times to try the probe before restarting the container (liveness probe) or marking the container as unhealthy (readiness probe).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#failure_threshold ContainerGroup#failure_threshold}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "failureThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? FailureThreshold
        {
            get;
            set;
        }

        private object? _httpGet;

        /// <summary>http_get block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#http_get ContainerGroup#http_get}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ContainerGroup.IContainerGroupContainerReadinessProbeHttpGet" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "httpGet", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.containerGroup.ContainerGroupContainerReadinessProbeHttpGet\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? HttpGet
        {
            get => _httpGet;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case azurerm.ContainerGroup.IContainerGroupContainerReadinessProbeHttpGet[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(azurerm.ContainerGroup.IContainerGroupContainerReadinessProbeHttpGet).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _httpGet = value;
            }
        }

        /// <summary>Number of seconds after the container has started before liveness or readiness probes are initiated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#initial_delay_seconds ContainerGroup#initial_delay_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "initialDelaySeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? InitialDelaySeconds
        {
            get;
            set;
        }

        /// <summary>How often (in seconds) to perform the probe.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#period_seconds ContainerGroup#period_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "periodSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? PeriodSeconds
        {
            get;
            set;
        }

        /// <summary>Minimum consecutive successes for the probe to be considered successful after having failed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#success_threshold ContainerGroup#success_threshold}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "successThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? SuccessThreshold
        {
            get;
            set;
        }

        /// <summary>Number of seconds after which the probe times out.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#timeout_seconds ContainerGroup#timeout_seconds}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TimeoutSeconds
        {
            get;
            set;
        }
    }
}
