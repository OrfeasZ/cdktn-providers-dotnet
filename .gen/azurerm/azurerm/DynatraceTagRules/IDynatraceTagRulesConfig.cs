using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DynatraceTagRules
{
    [JsiiInterface(nativeType: typeof(IDynatraceTagRulesConfig), fullyQualifiedName: "azurerm.dynatraceTagRules.DynatraceTagRulesConfig")]
    public interface IDynatraceTagRulesConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Name of the Dynatrace monitor.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#monitor_id DynatraceTagRules#monitor_id}
        /// </remarks>
        [JsiiProperty(name: "monitorId", typeJson: "{\"primitive\":\"string\"}")]
        string MonitorId
        {
            get;
        }

        /// <summary>Name of the Dynatrace tag rules.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#name DynatraceTagRules#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#id DynatraceTagRules#id}.</summary>
        /// <remarks>
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Id
        {
            get
            {
                return null;
            }
        }

        /// <summary>log_rule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#log_rule DynatraceTagRules#log_rule}
        /// </remarks>
        [JsiiProperty(name: "logRule", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesLogRule\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.DynatraceTagRules.IDynatraceTagRulesLogRule? LogRule
        {
            get
            {
                return null;
            }
        }

        /// <summary>metric_rule block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#metric_rule DynatraceTagRules#metric_rule}
        /// </remarks>
        [JsiiProperty(name: "metricRule", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesMetricRule\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.DynatraceTagRules.IDynatraceTagRulesMetricRule? MetricRule
        {
            get
            {
                return null;
            }
        }

        /// <summary>timeouts block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#timeouts DynatraceTagRules#timeouts}
        /// </remarks>
        [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesTimeouts\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        azurerm.DynatraceTagRules.IDynatraceTagRulesTimeouts? Timeouts
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDynatraceTagRulesConfig), fullyQualifiedName: "azurerm.dynatraceTagRules.DynatraceTagRulesConfig")]
        internal sealed class _Proxy : DeputyBase, azurerm.DynatraceTagRules.IDynatraceTagRulesConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Name of the Dynatrace monitor.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#monitor_id DynatraceTagRules#monitor_id}
            /// </remarks>
            [JsiiProperty(name: "monitorId", typeJson: "{\"primitive\":\"string\"}")]
            public string MonitorId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Name of the Dynatrace tag rules.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#name DynatraceTagRules#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#id DynatraceTagRules#id}.</summary>
            /// <remarks>
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Id
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>log_rule block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#log_rule DynatraceTagRules#log_rule}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "logRule", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesLogRule\"}", isOptional: true)]
            public azurerm.DynatraceTagRules.IDynatraceTagRulesLogRule? LogRule
            {
                get => GetInstanceProperty<azurerm.DynatraceTagRules.IDynatraceTagRulesLogRule?>();
            }

            /// <summary>metric_rule block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#metric_rule DynatraceTagRules#metric_rule}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "metricRule", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesMetricRule\"}", isOptional: true)]
            public azurerm.DynatraceTagRules.IDynatraceTagRulesMetricRule? MetricRule
            {
                get => GetInstanceProperty<azurerm.DynatraceTagRules.IDynatraceTagRulesMetricRule?>();
            }

            /// <summary>timeouts block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/dynatrace_tag_rules#timeouts DynatraceTagRules#timeouts}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeouts", typeJson: "{\"fqn\":\"azurerm.dynatraceTagRules.DynatraceTagRulesTimeouts\"}", isOptional: true)]
            public azurerm.DynatraceTagRules.IDynatraceTagRulesTimeouts? Timeouts
            {
                get => GetInstanceProperty<azurerm.DynatraceTagRules.IDynatraceTagRulesTimeouts?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
