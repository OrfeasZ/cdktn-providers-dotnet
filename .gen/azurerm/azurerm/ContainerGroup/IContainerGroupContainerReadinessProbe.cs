using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerGroup
{
    [JsiiInterface(nativeType: typeof(IContainerGroupContainerReadinessProbe), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupContainerReadinessProbe")]
    public interface IContainerGroupContainerReadinessProbe
    {
        /// <summary>Commands to be run to validate container readiness.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#exec ContainerGroup#exec}
        /// </remarks>
        [JsiiProperty(name: "exec", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Exec
        {
            get
            {
                return null;
            }
        }

        /// <summary>How many times to try the probe before restarting the container (liveness probe) or marking the container as unhealthy (readiness probe).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#failure_threshold ContainerGroup#failure_threshold}
        /// </remarks>
        [JsiiProperty(name: "failureThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? FailureThreshold
        {
            get
            {
                return null;
            }
        }

        /// <summary>http_get block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#http_get ContainerGroup#http_get}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ContainerGroup.IContainerGroupContainerReadinessProbeHttpGet" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "httpGet", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.containerGroup.ContainerGroupContainerReadinessProbeHttpGet\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? HttpGet
        {
            get
            {
                return null;
            }
        }

        /// <summary>Number of seconds after the container has started before liveness or readiness probes are initiated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#initial_delay_seconds ContainerGroup#initial_delay_seconds}
        /// </remarks>
        [JsiiProperty(name: "initialDelaySeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? InitialDelaySeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>How often (in seconds) to perform the probe.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#period_seconds ContainerGroup#period_seconds}
        /// </remarks>
        [JsiiProperty(name: "periodSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? PeriodSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>Minimum consecutive successes for the probe to be considered successful after having failed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#success_threshold ContainerGroup#success_threshold}
        /// </remarks>
        [JsiiProperty(name: "successThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SuccessThreshold
        {
            get
            {
                return null;
            }
        }

        /// <summary>Number of seconds after which the probe times out.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#timeout_seconds ContainerGroup#timeout_seconds}
        /// </remarks>
        [JsiiProperty(name: "timeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TimeoutSeconds
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerGroupContainerReadinessProbe), fullyQualifiedName: "azurerm.containerGroup.ContainerGroupContainerReadinessProbe")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerGroup.IContainerGroupContainerReadinessProbe
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Commands to be run to validate container readiness.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#exec ContainerGroup#exec}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "exec", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Exec
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>How many times to try the probe before restarting the container (liveness probe) or marking the container as unhealthy (readiness probe).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#failure_threshold ContainerGroup#failure_threshold}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "failureThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? FailureThreshold
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>http_get block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#http_get ContainerGroup#http_get}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="azurerm.ContainerGroup.IContainerGroupContainerReadinessProbeHttpGet" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpGet", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"azurerm.containerGroup.ContainerGroupContainerReadinessProbeHttpGet\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? HttpGet
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Number of seconds after the container has started before liveness or readiness probes are initiated.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#initial_delay_seconds ContainerGroup#initial_delay_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "initialDelaySeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? InitialDelaySeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>How often (in seconds) to perform the probe.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#period_seconds ContainerGroup#period_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "periodSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? PeriodSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Minimum consecutive successes for the probe to be considered successful after having failed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#success_threshold ContainerGroup#success_threshold}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "successThreshold", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SuccessThreshold
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Number of seconds after which the probe times out.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_group#timeout_seconds ContainerGroup#timeout_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeoutSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? TimeoutSeconds
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
