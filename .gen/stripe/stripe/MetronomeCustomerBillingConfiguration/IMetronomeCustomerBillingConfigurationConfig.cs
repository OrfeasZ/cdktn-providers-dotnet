using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomeCustomerBillingConfiguration
{
    [JsiiInterface(nativeType: typeof(IMetronomeCustomerBillingConfigurationConfig), fullyQualifiedName: "stripe.metronomeCustomerBillingConfiguration.MetronomeCustomerBillingConfigurationConfig")]
    public interface IMetronomeCustomerBillingConfigurationConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Provider-specific configuration object from CustomerBillingProviderConfigurationInput or CustomerRevenueSystemConfigurationInput.</summary>
        /// <remarks>
        /// Server-populated keys may be omitted from HCL. Terraform still stores this value in state; use an encrypted, access-controlled backend.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#configuration MetronomeCustomerBillingConfiguration#configuration}
        /// </remarks>
        [JsiiProperty(name: "configuration", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}")]
        System.Collections.Generic.IDictionary<string, object> Configuration
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#customer_id MetronomeCustomerBillingConfiguration#customer_id}.</summary>
        [JsiiProperty(name: "customerId", typeJson: "{\"primitive\":\"string\"}")]
        string CustomerId
        {
            get;
        }

        /// <summary>Maps to Metronome billing_provider or revenue provider. Terraform reserves the attribute name provider.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#provider_name MetronomeCustomerBillingConfiguration#provider_name}
        /// </remarks>
        [JsiiProperty(name: "providerName", typeJson: "{\"primitive\":\"string\"}")]
        string ProviderName
        {
            get;
        }

        /// <summary>Set false and apply before archiving this configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#deletion_protection MetronomeCustomerBillingConfiguration#deletion_protection}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "deletionProtection", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? DeletionProtection
        {
            get
            {
                return null;
            }
        }

        /// <summary>Invoice delivery method. Billing configuration creation needs this or delivery_method_id.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#delivery_method MetronomeCustomerBillingConfiguration#delivery_method}
        /// </remarks>
        [JsiiProperty(name: "deliveryMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DeliveryMethod
        {
            get
            {
                return null;
            }
        }

        /// <summary>Existing delivery method ID. The API returns this after creation.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#delivery_method_id MetronomeCustomerBillingConfiguration#delivery_method_id}
        /// </remarks>
        [JsiiProperty(name: "deliveryMethodId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DeliveryMethodId
        {
            get
            {
                return null;
            }
        }

        /// <summary>Billing tax provider, if set on create.</summary>
        /// <remarks>
        /// Metronome GET omits this field, so imported configurations should omit it unless they are being replaced.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#tax_provider MetronomeCustomerBillingConfiguration#tax_provider}
        /// </remarks>
        [JsiiProperty(name: "taxProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TaxProvider
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomeCustomerBillingConfigurationConfig), fullyQualifiedName: "stripe.metronomeCustomerBillingConfiguration.MetronomeCustomerBillingConfigurationConfig")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomeCustomerBillingConfiguration.IMetronomeCustomerBillingConfigurationConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Provider-specific configuration object from CustomerBillingProviderConfigurationInput or CustomerRevenueSystemConfigurationInput.</summary>
            /// <remarks>
            /// Server-populated keys may be omitted from HCL. Terraform still stores this value in state; use an encrypted, access-controlled backend.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#configuration MetronomeCustomerBillingConfiguration#configuration}
            /// </remarks>
            [JsiiProperty(name: "configuration", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}")]
            public System.Collections.Generic.IDictionary<string, object> Configuration
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#customer_id MetronomeCustomerBillingConfiguration#customer_id}.</summary>
            [JsiiProperty(name: "customerId", typeJson: "{\"primitive\":\"string\"}")]
            public string CustomerId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Maps to Metronome billing_provider or revenue provider. Terraform reserves the attribute name provider.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#provider_name MetronomeCustomerBillingConfiguration#provider_name}
            /// </remarks>
            [JsiiProperty(name: "providerName", typeJson: "{\"primitive\":\"string\"}")]
            public string ProviderName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Set false and apply before archiving this configuration.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#deletion_protection MetronomeCustomerBillingConfiguration#deletion_protection}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "deletionProtection", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? DeletionProtection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Invoice delivery method. Billing configuration creation needs this or delivery_method_id.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#delivery_method MetronomeCustomerBillingConfiguration#delivery_method}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "deliveryMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DeliveryMethod
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Existing delivery method ID. The API returns this after creation.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#delivery_method_id MetronomeCustomerBillingConfiguration#delivery_method_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "deliveryMethodId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DeliveryMethodId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Billing tax provider, if set on create.</summary>
            /// <remarks>
            /// Metronome GET omits this field, so imported configurations should omit it unless they are being replaced.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_customer_billing_configuration#tax_provider MetronomeCustomerBillingConfiguration#tax_provider}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "taxProvider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TaxProvider
            {
                get => GetInstanceProperty<string?>();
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
