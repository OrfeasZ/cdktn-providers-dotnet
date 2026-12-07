using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet)
        {
            return new DeputyProps(new object?[]{terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageCreditsAccessScheduleScheduleItemsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putDuration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration\"}}]")]
        public virtual void PutDuration(stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putStartingAtOffset", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset\"}}]")]
        public virtual void PutStartingAtOffset(stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset)}, new object[]{@value});
        }

        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDurationOutputReference Duration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDurationOutputReference>()!;
        }

        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffsetOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffsetOutputReference StartingAtOffset
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffsetOutputReference>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "amountInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? AmountInput
        {
            get => GetInstanceProperty<double?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "durationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsDuration\"}]}}", isOptional: true)]
        public virtual object? DurationInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startingAtOffsetInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItemsStartingAtOffset\"}]}}", isOptional: true)]
        public virtual object? StartingAtOffsetInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiProperty(name: "amount", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double Amount
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItems" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageCreditsAccessScheduleScheduleItems\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItems cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageCreditsAccessScheduleScheduleItems).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
