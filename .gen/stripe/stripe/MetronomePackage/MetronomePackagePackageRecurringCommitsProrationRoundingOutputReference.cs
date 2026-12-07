using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.MetronomePackage
{
    [JsiiClass(nativeType: typeof(stripe.MetronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference), fullyQualifiedName: "stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected MetronomePackagePackageRecurringCommitsProrationRoundingOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiMethod(name: "putAccess", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccess\"}}]")]
        public virtual void PutAccess(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess)}, new object[]{@value});
        }

        [JsiiMethod(name: "putInvoice", parametersJson: "[{\"name\":\"value\",\"type\":{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice\"}}]")]
        public virtual void PutInvoice(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice @value)
        {
            InvokeInstanceVoidMethod(new System.Type[]{typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice)}, new object[]{@value});
        }

        [JsiiMethod(name: "resetAccess")]
        public virtual void ResetAccess()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetInvoice")]
        public virtual void ResetInvoice()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiProperty(name: "access", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccessOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccessOutputReference Access
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccessOutputReference>()!;
        }

        [JsiiProperty(name: "invoice", typeJson: "{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoiceOutputReference\"}")]
        public virtual stripe.MetronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoiceOutputReference Invoice
        {
            get => GetInstanceProperty<stripe.MetronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoiceOutputReference>()!;
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingAccess" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "accessInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingAccess\"}]}}", isOptional: true)]
        public virtual object? AccessInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRoundingInvoice" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "invoiceInput", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRoundingInvoice\"}]}}", isOptional: true)]
        public virtual object? InvoiceInput
        {
            get => GetInstanceProperty<object?>();
        }

        /// <remarks>
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or <see cref="stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding" /></para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"fqn\":\"stripe.metronomePackage.MetronomePackagePackageRecurringCommitsProrationRounding\"}]}}", isOptional: true)]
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
                        case stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(stripe.MetronomePackage.IMetronomePackagePackageRecurringCommitsProrationRounding).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                SetInstanceProperty(value);
            }
        }
    }
}
