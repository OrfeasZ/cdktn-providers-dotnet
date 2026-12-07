using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putCap", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap\"}}]")]
        public virtual void PutCap(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetCap")]
        public virtual void ResetCap()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "cap", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCapOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCapOutputReference Cap
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCapOutputReference>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "capInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfigurationCap\"}]}}", isOptional: true)]
        public virtual object? CapInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "paymentFractionInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? PaymentFractionInput
        {
            get => GetInstanceProperty<double?>();
        }

        [JsiiProperty(name: "paymentFraction", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double PaymentFraction
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackagePrepaidBalanceThresholdConfigurationDiscountConfiguration).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
