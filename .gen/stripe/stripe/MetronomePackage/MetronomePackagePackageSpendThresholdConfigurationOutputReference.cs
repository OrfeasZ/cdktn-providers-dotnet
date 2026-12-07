using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MetronomePackagePackageSpendThresholdConfigurationOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MetronomePackagePackageSpendThresholdConfigurationOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected MetronomePackagePackageSpendThresholdConfigurationOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageSpendThresholdConfigurationOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putCommit", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommit\"}}]")]
        public virtual void PutCommit(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit)}, new object[]{@value});
        }

        [JsiiMethod(name: "putDiscountConfiguration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration\"}}]")]
        public virtual void PutDiscountConfiguration(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putPaymentGateConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}}]")]
        public virtual void PutPaymentGateConfig(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetDiscountConfiguration")]
        public virtual void ResetDiscountConfiguration()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommitOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommitOutputReference Commit
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommitOutputReference>()!;
        }

        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationOutputReference DiscountConfiguration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfigurationOutputReference>()!;
        }

        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference PaymentGateConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfigOutputReference>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationCommit" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "commitInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationCommit\"}]}}", isOptional: true)]
        public virtual object? CommitInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "discountConfigurationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationDiscountConfiguration\"}]}}", isOptional: true)]
        public virtual object? DiscountConfigurationInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "isEnabledInput", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        public virtual object? IsEnabledInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "paymentGateConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfigurationPaymentGateConfig\"}]}}", isOptional: true)]
        public virtual object? PaymentGateConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "thresholdAmountInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? ThresholdAmountInput
        {
            get => GetInstanceProperty<double?>();
        }

        /// <remarks>
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isEnabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public virtual object IsEnabled
        {
            get => GetInstanceProperty<object>()!;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }

        [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double ThresholdAmount
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSpendThresholdConfiguration\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSpendThresholdConfiguration).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
