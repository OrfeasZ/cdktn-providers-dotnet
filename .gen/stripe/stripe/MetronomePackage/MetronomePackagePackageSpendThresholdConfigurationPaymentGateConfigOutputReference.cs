using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putPrecalculatedTaxConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig\"}}]")]
        public virtual void PutPrecalculatedTaxConfig(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "putStripeConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig\"}}]")]
        public virtual void PutStripeConfig(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetPrecalculatedTaxConfig")]
        public virtual void ResetPrecalculatedTaxConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetStripeConfig")]
        public virtual void ResetStripeConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTaxType")]
        public virtual void ResetTaxType()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "precalculatedTaxConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfigOutputReference PrecalculatedTaxConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfigOutputReference>()!;
        }

        [JsiiProperty(name: "stripeConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfigOutputReference StripeConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfigOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "paymentGateTypeInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? PaymentGateTypeInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "precalculatedTaxConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigPrecalculatedTaxConfig\"}]}}", isOptional: true)]
        public virtual object? PrecalculatedTaxConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "stripeConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigStripeConfig\"}]}}", isOptional: true)]
        public virtual object? StripeConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "taxTypeInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TaxTypeInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "paymentGateType", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string PaymentGateType
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "taxType", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TaxType
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}]}}", isOptional: true)]
        public virtual object? InternalValue
        {
            get => GetInstanceProperty<object?>();
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
