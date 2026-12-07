using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_get_subscription_quantity_history_v1 stripe_metronome_get_subscription_quantity_history_v1}.</summary>
    [JsiiClass(nativeType: typeof(stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1.DataStripeMetronomeGetSubscriptionQuantityHistoryV1), fullyQualifiedName: "stripe.dataStripeMetronomeGetSubscriptionQuantityHistoryV1.DataStripeMetronomeGetSubscriptionQuantityHistoryV1", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"optional\":true,\"type\":{\"fqn\":\"stripe.dataStripeMetronomeGetSubscriptionQuantityHistoryV1.DataStripeMetronomeGetSubscriptionQuantityHistoryV1Config\"}}]")]
    public class DataStripeMetronomeGetSubscriptionQuantityHistoryV1 : Io.Cdktn.TerraformDataSource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_get_subscription_quantity_history_v1 stripe_metronome_get_subscription_quantity_history_v1} Data Source.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public DataStripeMetronomeGetSubscriptionQuantityHistoryV1(Constructs.Construct scope, string id, stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1.IDataStripeMetronomeGetSubscriptionQuantityHistoryV1Config? config = null): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1.IDataStripeMetronomeGetSubscriptionQuantityHistoryV1Config? config = null)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataStripeMetronomeGetSubscriptionQuantityHistoryV1(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataStripeMetronomeGetSubscriptionQuantityHistoryV1(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a DataStripeMetronomeGetSubscriptionQuantityHistoryV1 resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the DataStripeMetronomeGetSubscriptionQuantityHistoryV1 to import.</param>
        /// <param name="importFromId">The id of the existing DataStripeMetronomeGetSubscriptionQuantityHistoryV1 that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the DataStripeMetronomeGetSubscriptionQuantityHistoryV1 to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the DataStripeMetronomeGetSubscriptionQuantityHistoryV1 to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_get_subscription_quantity_history_v1#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing DataStripeMetronomeGetSubscriptionQuantityHistoryV1 that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the DataStripeMetronomeGetSubscriptionQuantityHistoryV1 to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1.DataStripeMetronomeGetSubscriptionQuantityHistoryV1), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
        }

        [JsiiMethod(name: "resetPathParams")]
        public virtual void ResetPathParams()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetQueryParams")]
        public virtual void ResetQueryParams()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRequest")]
        public virtual void ResetRequest()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "resetRequestJson")]
        public virtual void ResetRequestJson()
        {
            InvokeInstanceVoidMethod(new System.Type[]{}, new object[]{});
        }

        [JsiiMethod(name: "synthesizeAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiMethod(name: "synthesizeHclAttributes", returnsJson: "{\"type\":{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}}")]
        protected override System.Collections.Generic.IDictionary<string, object> SynthesizeHclAttributes()
        {
            return InvokeInstanceMethod<System.Collections.Generic.IDictionary<string, object>>(new System.Type[]{}, new object[]{})!;
        }

        [JsiiProperty(name: "tfResourceType", typeJson: "{\"primitive\":\"string\"}")]
        public static string TfResourceType
        {
            get;
        }
        = GetStaticProperty<string>(typeof(stripe.DataStripeMetronomeGetSubscriptionQuantityHistoryV1.DataStripeMetronomeGetSubscriptionQuantityHistoryV1))!;

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "responseBase64", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ResponseBase64
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "responseJson", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string ResponseJson
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "pathParamsInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public virtual System.Collections.Generic.IDictionary<string, string>? PathParamsInput
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "queryParamsInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        public virtual System.Collections.Generic.IDictionary<string, string>? QueryParamsInput
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "requestInput", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}", isOptional: true)]
        public virtual System.Collections.Generic.IDictionary<string, object>? RequestInput
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>?>();
        }

        [JsiiOptional]
        [JsiiProperty(name: "requestJsonInput", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public virtual string? RequestJsonInput
        {
            get => GetInstanceProperty<string?>();
        }

        [JsiiProperty(name: "pathParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}")]
        public virtual System.Collections.Generic.IDictionary<string, string> PathParams
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "queryParams", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}")]
        public virtual System.Collections.Generic.IDictionary<string, string> QueryParams
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "request", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"any\"},\"kind\":\"map\"}}")]
        public virtual System.Collections.Generic.IDictionary<string, object> Request
        {
            get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, object>>()!;
            set => SetInstanceProperty(value);
        }

        [JsiiProperty(name: "requestJson", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string RequestJson
        {
            get => GetInstanceProperty<string>()!;
            set => SetInstanceProperty(value);
        }
    }
}
