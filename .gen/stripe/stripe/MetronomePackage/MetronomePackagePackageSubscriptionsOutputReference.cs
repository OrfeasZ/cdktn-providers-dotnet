using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageSubscriptionsOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageSubscriptionsOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"the index of this item in the list.\"},\"name\":\"complexObjectIndex\",\"type\":{\"primitive\":\"number\"}},{\"docs\":{\"summary\":\"whether the list is wrapping a set (will add tolist() to be able to access an item via an index).\"},\"name\":\"complexObjectIsFromSet\",\"type\":{\"primitive\":\"boolean\"}}]")]
    public class MetronomePackagePackageSubscriptionsOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        /// <param name="complexObjectIndex">the index of this item in the list.</param>
        /// <param name="complexObjectIsFromSet">whether the list is wrapping a set (will add tolist() to be able to access an item via an index).</param>
        public MetronomePackagePackageSubscriptionsOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute, double complexObjectIndex, bool complexObjectIsFromSet): base(_MakeDeputyProps(terraformResource, terraformAttribute, complexObjectIndex, complexObjectIsFromSet))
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
        protected MetronomePackagePackageSubscriptionsOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageSubscriptionsOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putBillingCycleConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig\"}}]")]
        public virtual void PutBillingCycleConfig(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "putDuration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsDuration\"}}]")]
        public virtual void PutDuration(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putPaymentGateConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig\"}}]")]
        public virtual void PutPaymentGateConfig(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "putProration", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration\"}}]")]
        public virtual void PutProration(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration)}, new object[]{@value});
        }

        [JsiiMethod(name: "putSeatConfig", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig\"}}]")]
        public virtual void PutSeatConfig(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig)}, new object[]{@value});
        }

        [JsiiMethod(name: "putStartingAtOffset", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffset\"}}]")]
        public virtual void PutStartingAtOffset(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset)}, new object[]{@value});
        }

        [JsiiMethod(name: "putSubscriptionRate", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate\"}}]")]
        public virtual void PutSubscriptionRate(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetBillingCycleConfig")]
        public virtual void ResetBillingCycleConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetCustomFields")]
        public virtual void ResetCustomFields()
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

        [JsiiMethod(name: "resetInitialQuantity")]
        public virtual void ResetInitialQuantity()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetName")]
        public virtual void ResetName()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetPaymentGateConfig")]
        public virtual void ResetPaymentGateConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetQuantityManagementMode")]
        public virtual void ResetQuantityManagementMode()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSeatConfig")]
        public virtual void ResetSeatConfig()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetStartingAtOffset")]
        public virtual void ResetStartingAtOffset()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetSubscriptionAlias")]
        public virtual void ResetSubscriptionAlias()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetTemporaryId")]
        public virtual void ResetTemporaryId()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "billingCycleConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfigOutputReference BillingCycleConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfigOutputReference>()!;
        }

        [JsiiProperty(name: "duration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsDurationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsDurationOutputReference Duration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsDurationOutputReference>()!;
        }

        [JsiiProperty(name: "paymentGateConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfigOutputReference PaymentGateConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfigOutputReference>()!;
        }

        [JsiiProperty(name: "proration", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProrationOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsProrationOutputReference Proration
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsProrationOutputReference>()!;
        }

        [JsiiProperty(name: "seatConfig", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfigOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsSeatConfigOutputReference SeatConfig
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsSeatConfigOutputReference>()!;
        }

        [JsiiProperty(name: "startingAtOffset", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffsetOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffsetOutputReference StartingAtOffset
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffsetOutputReference>()!;
        }

        [JsiiProperty(name: "subscriptionRate", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRateOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRateOutputReference SubscriptionRate
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRateOutputReference>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsBillingCycleConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "billingCycleConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsBillingCycleConfig\"}]}}", isOptional: true)]
        public virtual object? BillingCycleConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "collectionScheduleInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? CollectionScheduleInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "customFieldsInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public virtual System.Collections.Generic.IDictionary<string, string>? CustomFieldsInput
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "descriptionInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? DescriptionInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsDuration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "durationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsDuration\"}]}}", isOptional: true)]
        public virtual object? DurationInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "initialQuantityInput", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public virtual double? InitialQuantityInput
        {
            get => GetInstanceProperty<double?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "nameInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? NameInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsPaymentGateConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "paymentGateConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsPaymentGateConfig\"}]}}", isOptional: true)]
        public virtual object? PaymentGateConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsProration" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "prorationInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsProration\"}]}}", isOptional: true)]
        public virtual object? ProrationInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "quantityManagementModeInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? QuantityManagementModeInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSeatConfig" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "seatConfigInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSeatConfig\"}]}}", isOptional: true)]
        public virtual object? SeatConfigInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsStartingAtOffset" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "startingAtOffsetInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsStartingAtOffset\"}]}}", isOptional: true)]
        public virtual object? StartingAtOffsetInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "subscriptionAliasInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? SubscriptionAliasInput
        {
            get => GetInstanceProperty<string?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptionsSubscriptionRate" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subscriptionRateInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptionsSubscriptionRate\"}]}}", isOptional: true)]
        public virtual object? SubscriptionRateInput
        {
            get => GetInstanceProperty<object?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "temporaryIdInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? TemporaryIdInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "collectionSchedule", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string CollectionSchedule
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "customFields", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}")]
        public virtual System.Collections.Generic.IDictionary<string, string> CustomFields
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Description
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "initialQuantity", typeJson: "{\"primitive\":\"number\"}")]
        public virtual double InitialQuantity
        {
            get => GetInstanceProperty<double>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Name
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "quantityManagementMode", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string QuantityManagementMode
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "subscriptionAlias", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string SubscriptionAlias
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "temporaryId", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string TemporaryId
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageSubscriptions" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageSubscriptions\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackageSubscriptions cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageSubscriptions).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
