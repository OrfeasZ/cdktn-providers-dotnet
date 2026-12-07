using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCreditsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class MetronomePackagePackageRecurringCreditsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public MetronomePackagePackageRecurringCreditsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected MetronomePackagePackageRecurringCreditsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageRecurringCreditsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putAccessAmount", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsAccessAmount\"}}]")]
        public virtual void PutAccessAmount(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsAccessAmount @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsAccessAmount)}, new object[]{@value});
        }

        [JsiiMethod(name: "putCommitDuration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsCommitDuration\"}}]")]
        public virtual void PutCommitDuration(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsCommitDuration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsCommitDuration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putDuration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsDuration\"}}]")]
        public virtual void PutDuration(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsDuration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsDuration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putProrationRounding", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding\"}}]")]
        public virtual void PutProrationRounding(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding)}, new object[]{@value});
        }

        /// <param name="value">Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers" />)[]</param>
        [JsiiMethod(name: "putSpecifiers", parametersJson: "[{\"name\":\"value\",\"type\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSpecifiers\"},\"kind\":\"array\"}}]}}}]")]
        public virtual void PutSpecifiers(object @value)
        {
            if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
            {
                switch (@value)
                {
                    case Io.Cdktn.IResolvable cast_2ed7d7:
                        break;
                    case stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers[] cast_2ed7d7:
                        break;
                    case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_2ed7d7:
                        // Not enough information to type-check...
                        break;
                    case null:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers).FullName}[]; received null", nameof(@value));
                    default:
                        throw new System.ArgumentException($"Expected argument {nameof(@value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers).FullName}[]; received {@value.GetType().FullName}", nameof(@value));
                }
            }
            InvokeInstanceVoidMethod(new System.Type[]{typeof(object)}, new object[]{@value});
        }

        [JsiiMethod(name: "putStartingAtOffset", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffset\"}}]")]
        public virtual void PutStartingAtOffset(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsStartingAtOffset @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsStartingAtOffset)}, new object[]{@value});
        }

        [JsiiMethod(name: "putSubscriptionConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfig\"}}]")]
        public virtual void PutSubscriptionConfig(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetApplicableProductIds")]
        public virtual void ResetApplicableProductIds()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetApplicableProductTags")]
        public virtual void ResetApplicableProductTags()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetDescription")]
        public virtual void ResetDescription()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetDuration")]
        public virtual void ResetDuration()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetName")]
        public virtual void ResetName()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetProration")]
        public virtual void ResetProration()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetProrationRounding")]
        public virtual void ResetProrationRounding()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRateType")]
        public virtual void ResetRateType()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRecurrenceFrequency")]
        public virtual void ResetRecurrenceFrequency()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRolloverFraction")]
        public virtual void ResetRolloverFraction()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSpecifiers")]
        public virtual void ResetSpecifiers()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSubscriptionConfig")]
        public virtual void ResetSubscriptionConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTemporaryId")]
        public virtual void ResetTemporaryId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "accessAmount", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsAccessAmountOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsAccessAmountOutputReference AccessAmount
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsAccessAmountOutputReference>()!;
        }

        [JsiiProperty(name: "commitDuration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsCommitDurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsCommitDurationOutputReference CommitDuration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsCommitDurationOutputReference>()!;
        }

        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsDurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsDurationOutputReference Duration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsDurationOutputReference>()!;
        }

        [JsiiProperty(name: "prorationRounding", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingOutputReference ProrationRounding
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsProrationRoundingOutputReference>()!;
        }

        [JsiiProperty(name: "specifiers", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSpecifiersList\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsSpecifiersList Specifiers
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsSpecifiersList>()!;
        }

        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffsetOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffsetOutputReference StartingAtOffset
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffsetOutputReference>()!;
        }

        [JsiiProperty(name: "subscriptionConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigOutputReference SubscriptionConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfigOutputReference>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsAccessAmount" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "accessAmountInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsAccessAmount\"}]}}", isOptional: true)]
        public virtual object? AccessAmountInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "applicableProductIdsInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public virtual string[]? ApplicableProductIdsInput
        {
            get => GetInstanceProperty<string[]?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "applicableProductTagsInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public virtual string[]? ApplicableProductTagsInput
        {
            get => GetInstanceProperty<string[]?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsCommitDuration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "commitDurationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsCommitDuration\"}]}}", isOptional: true)]
        public virtual object? CommitDurationInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "descriptionInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? DescriptionInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsDuration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "durationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsDuration\"}]}}", isOptional: true)]
        public virtual object? DurationInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "nameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? NameInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "priorityInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? PriorityInput
        {
            get => GetInstanceProperty<double?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "productIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? ProductIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "prorationInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? ProrationInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsProrationRounding" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "prorationRoundingInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsProrationRounding\"}]}}", isOptional: true)]
        public virtual object? ProrationRoundingInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "rateTypeInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RateTypeInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "recurrenceFrequencyInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RecurrenceFrequencyInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "rolloverFractionInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? RolloverFractionInput
        {
            get => GetInstanceProperty<double?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSpecifiers" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "specifiersInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSpecifiers\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public virtual object? SpecifiersInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsStartingAtOffset" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startingAtOffsetInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsStartingAtOffset\"}]}}", isOptional: true)]
        public virtual object? StartingAtOffsetInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCreditsSubscriptionConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subscriptionConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCreditsSubscriptionConfig\"}]}}", isOptional: true)]
        public virtual object? SubscriptionConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "temporaryIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TemporaryIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "applicableProductIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] ApplicableProductIds
        {
            get => GetInstanceProperty<string[]>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "applicableProductTags", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        public virtual string[] ApplicableProductTags
        {
            get => GetInstanceProperty<string[]>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Description
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Name
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double Priority
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "productId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ProductId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "proration", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Proration
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "rateType", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RateType
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "recurrenceFrequency", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RecurrenceFrequency
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "rolloverFraction", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double RolloverFraction
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TemporaryId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCredits\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCredits).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
