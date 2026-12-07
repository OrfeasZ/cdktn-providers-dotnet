using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiInterface(nativeType: typeof(IMetronomePackagePackageCommits), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommits")]
    public interface IMetronomePackagePackageCommits
    {
        /// <summary>Required: Schedule for distributing the commit to the customer.</summary>
        /// <remarks>
        /// For "POSTPAID" commits only one schedule item is allowed and amount must match invoice_schedule total.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_schedule MetronomePackage#access_schedule}
        /// </remarks>
        [JsiiProperty(name: "accessSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessSchedule\"}")]
        stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessSchedule AccessSchedule
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}.</summary>
        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        string ProductId
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#type MetronomePackage#type}.</summary>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        string Type
        {
            get;
        }

        /// <summary>Which products the commit applies to.</summary>
        /// <remarks>
        /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
        /// </remarks>
        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicableProductIds
        {
            get
            {
                return null;
            }
        }

        /// <summary>Which tags the commit applies to.</summary>
        /// <remarks>
        /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
        /// </remarks>
        [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? ApplicableProductTags
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_fields MetronomePackage#custom_fields}.</summary>
        [JsiiProperty(name: "customFields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? CustomFields
        {
            get
            {
                return null;
            }
        }

        /// <summary>Used only in UI/API. It is not exposed to end customers.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}
        /// </remarks>
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Description
        {
            get
            {
                return null;
            }
        }

        /// <summary>Required for "POSTPAID" commits: the true up invoice will be generated at this time and only one schedule item is allowed;</summary>
        /// <remarks>
        /// the total must match access_schedule amount. Optional for "PREPAID" commits: if not provided, this will be a "complimentary" commit with no invoice.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_schedule MetronomePackage#invoice_schedule}
        /// </remarks>
        [JsiiProperty(name: "invoiceSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceSchedule\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceSchedule? InvoiceSchedule
        {
            get
            {
                return null;
            }
        }

        /// <summary>displayed on invoices.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Name
        {
            get
            {
                return null;
            }
        }

        /// <summary>If multiple commits are applicable, the one with the lower priority will apply first.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Priority
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_type MetronomePackage#rate_type}.</summary>
        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RateType
        {
            get
            {
                return null;
            }
        }

        /// <summary>Fraction of unused segments that will be rolled over. Must be between 0 and 1.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
        /// </remarks>
        [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RolloverFraction
        {
            get
            {
                return null;
            }
        }

        /// <summary>List of filters that determine what kind of customer usage draws down a commit or credit.</summary>
        /// <remarks>
        /// A customer's usage needs to meet the condition of at least one of the specifiers to contribute to a commit's or credit's drawdown. This field cannot be used together with <c>applicable_product_ids</c> or <c>applicable_product_tags</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#specifiers MetronomePackage#specifiers}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommitsSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Specifiers
        {
            get
            {
                return null;
            }
        }

        /// <summary>A temporary ID for the commit that can be used to reference the commit for commit specific overrides.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#temporary_id MetronomePackage#temporary_id}
        /// </remarks>
        [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TemporaryId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IMetronomePackagePackageCommits), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCommits")]
        internal sealed class _Proxy : DeputyBase, stripe.MetronomePackage.IMetronomePackagePackageCommits
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Required: Schedule for distributing the commit to the customer.</summary>
            /// <remarks>
            /// For "POSTPAID" commits only one schedule item is allowed and amount must match invoice_schedule total.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#access_schedule MetronomePackage#access_schedule}
            /// </remarks>
            [JsiiProperty(name: "accessSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsAccessSchedule\"}")]
            public stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessSchedule AccessSchedule
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageCommitsAccessSchedule>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#product_id MetronomePackage#product_id}.</summary>
            [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
            public string ProductId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#type MetronomePackage#type}.</summary>
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
            public string Type
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Which products the commit applies to.</summary>
            /// <remarks>
            /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_ids MetronomePackage#applicable_product_ids}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicableProductIds
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Which tags the commit applies to.</summary>
            /// <remarks>
            /// If applicable_product_ids, applicable_product_tags or specifiers are not provided, the commit applies to all products.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#applicable_product_tags MetronomePackage#applicable_product_tags}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? ApplicableProductTags
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#custom_fields MetronomePackage#custom_fields}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "customFields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? CustomFields
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }

            /// <summary>Used only in UI/API. It is not exposed to end customers.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#description MetronomePackage#description}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Description
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Required for "POSTPAID" commits: the true up invoice will be generated at this time and only one schedule item is allowed;</summary>
            /// <remarks>
            /// the total must match access_schedule amount. Optional for "PREPAID" commits: if not provided, this will be a "complimentary" commit with no invoice.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#invoice_schedule MetronomePackage#invoice_schedule}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "invoiceSchedule", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsInvoiceSchedule\"}", isOptional: true)]
            public stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceSchedule? InvoiceSchedule
            {
                get => GetInstanceProperty<stripe.MetronomePackage.IMetronomePackagePackageCommitsInvoiceSchedule?>();
            }

            /// <summary>displayed on invoices.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#name MetronomePackage#name}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Name
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>If multiple commits are applicable, the one with the lower priority will apply first.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#priority MetronomePackage#priority}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Priority
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rate_type MetronomePackage#rate_type}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RateType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Fraction of unused segments that will be rolled over. Must be between 0 and 1.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#rollover_fraction MetronomePackage#rollover_fraction}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RolloverFraction
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>List of filters that determine what kind of customer usage draws down a commit or credit.</summary>
            /// <remarks>
            /// A customer's usage needs to meet the condition of at least one of the specifiers to contribute to a commit's or credit's drawdown. This field cannot be used together with <c>applicable_product_ids</c> or <c>applicable_product_tags</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#specifiers MetronomePackage#specifiers}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageCommitsSpecifiers" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "specifiers", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCommitsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Specifiers
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>A temporary ID for the commit that can be used to reference the commit for commit specific overrides.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/resources/metronome_package#temporary_id MetronomePackage#temporary_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TemporaryId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
