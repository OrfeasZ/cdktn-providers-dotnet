using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackagePrepaidBalanceThresholdConfigurationOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putCommit", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit\"}}]")]
        public virtual void PutCommit(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit)}, new object[]{@value});
        }

        [JsiiMethod(name: "putDiscountConfiguration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}}]")]
        public virtual void PutDiscountConfiguration(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putPaymentGateConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig\"}}]")]
        public virtual void PutPaymentGateConfig(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig)}, new object[]{@value});
        }

        /// <param name="value">Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers" />)[]</param>
        [JsiiMethod(name: "putThresholdBalanceSpecifiers", parametersJson: "[{\"name\":\"value\",\"type\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers\"},\"kind\":\"array\"}}]}}}]")]
        public virtual void PutThresholdBalanceSpecifiers(object @value)
        {
            if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
            {
                switch (@value)
                {
                    case Io.Cdktn.IResolvable cast_2ed7d7:
                        break;
                    case stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers[] cast_2ed7d7:
                        break;
                    case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_2ed7d7:
                        // Not enough information to type-check...
                        break;
                    case null:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers).FullName}[]; received null", nameof(@value));
                    default:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers).FullName}[]; received {@value.GetType().FullName}", nameof(@value));
                }
            }
            InvokeInstanceVoidMethod(new System.Type[]{typeof(object)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetCustomCreditTypeId")]
        public virtual void ResetCustomCreditTypeId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetDiscountConfiguration")]
        public virtual void ResetDiscountConfiguration()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetThresholdBalanceSpecifiers")]
        public virtual void ResetThresholdBalanceSpecifiers()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "commit", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitOutputReference Commit
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommitOutputReference>()!;
        }

        [JsiiProperty(name: "discountConfiguration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference DiscountConfiguration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference>()!;
        }

        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigOutputReference PaymentGateConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfigOutputReference>()!;
        }

        [JsiiProperty(name: "thresholdBalanceSpecifiers", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersList\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersList ThresholdBalanceSpecifiers
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiersList>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "commitInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationCommit\"}]}}", isOptional: true)]
        public virtual object? CommitInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "customCreditTypeIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? CustomCreditTypeIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "discountConfigurationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}]}}", isOptional: true)]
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
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "paymentGateConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationPaymentGateConfig\"}]}}", isOptional: true)]
        public virtual object? PaymentGateConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "rechargeToAmountInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? RechargeToAmountInput
        {
            get => GetInstanceProperty<double?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "thresholdAmountInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? ThresholdAmountInput
        {
            get => GetInstanceProperty<double?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "thresholdBalanceSpecifiersInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationThresholdBalanceSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public virtual object? ThresholdBalanceSpecifiersInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiProperty(name: "customCreditTypeId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CustomCreditTypeId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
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

        [JsiiProperty(name: "rechargeToAmount", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double RechargeToAmount
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "thresholdAmount", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double ThresholdAmount
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfiguration\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfiguration).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
