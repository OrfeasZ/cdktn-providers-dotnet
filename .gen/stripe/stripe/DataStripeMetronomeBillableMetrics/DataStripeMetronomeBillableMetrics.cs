using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace stripe.DataStripeMetronomeBillableMetrics
{
    /// <summary>Represents a {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_billable_metrics stripe_metronome_billable_metrics}.</summary>
    [JsiiClass(nativeType: typeof(stripe.DataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetrics), fullyQualifiedName: "stripe.dataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetrics", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"remarks\":\"Must be unique amongst siblings in the same scope\",\"summary\":\"The scoped construct ID.\"},\"name\":\"id\",\"type\":{\"primitive\":\"string\"}},{\"name\":\"config\",\"optional\":true,\"type\":{\"fqn\":\"stripe.dataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetricsConfig\"}}]")]
    public class DataStripeMetronomeBillableMetrics : Io.Cdktn.TerraformDataSource
    {
        /// <summary>Create a new {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_billable_metrics stripe_metronome_billable_metrics} Data Source.</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="id">The scoped construct ID.</param>
        public DataStripeMetronomeBillableMetrics(Constructs.Construct scope, string id, stripe.DataStripeMetronomeBillableMetrics.IDataStripeMetronomeBillableMetricsConfig? config = null): base(_MakeDeputyProps(scope, id, config))
        {
        }

        [System.Runtime.CompilerServices.MethodImpl(System.Runtime.CompilerServices.MethodImplOptions.AggressiveInlining)]
        private static DeputyProps _MakeDeputyProps(Constructs.Construct scope, string id, stripe.DataStripeMetronomeBillableMetrics.IDataStripeMetronomeBillableMetricsConfig? config = null)
        {
            return new DeputyProps(new object?[]{scope, id, config});
        }

        /// <summary>Used by jsii to construct an instance of this class from a Javascript-owned object reference</summary>
        /// <param name="reference">The Javascript-owned object reference</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataStripeMetronomeBillableMetrics(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataStripeMetronomeBillableMetrics(DeputyProps props): base(props)
        {
        }

        /// <summary>Generates CDKTN code for importing a DataStripeMetronomeBillableMetrics resource upon running "cdktn plan &lt;stack-name&gt;".</summary>
        /// <param name="scope">The scope in which to define this construct.</param>
        /// <param name="importToId">The construct id used in the generated config for the DataStripeMetronomeBillableMetrics to import.</param>
        /// <param name="importFromId">The id of the existing DataStripeMetronomeBillableMetrics that should be imported.</param>
        /// <param name="provider">? Optional instance of the provider where the DataStripeMetronomeBillableMetrics to import is found.</param>
        [JsiiMethod(name: "generateConfigForImport", returnsJson: "{\"type\":{\"fqn\":\"cdktn.ImportableResource\"}}", parametersJson: "[{\"docs\":{\"summary\":\"The scope in which to define this construct.\"},\"name\":\"scope\",\"type\":{\"fqn\":\"constructs.Construct\"}},{\"docs\":{\"summary\":\"The construct id used in the generated config for the DataStripeMetronomeBillableMetrics to import.\"},\"name\":\"importToId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"remarks\":\"Refer to the {@link https://registry.terraform.io/providers/stripe/stripe/0.4.0/docs/data-sources/metronome_billable_metrics#import import section} in the documentation of this resource for the id to use\",\"summary\":\"The id of the existing DataStripeMetronomeBillableMetrics that should be imported.\"},\"name\":\"importFromId\",\"type\":{\"primitive\":\"string\"}},{\"docs\":{\"summary\":\"? Optional instance of the provider where the DataStripeMetronomeBillableMetrics to import is found.\"},\"name\":\"provider\",\"optional\":true,\"type\":{\"fqn\":\"cdktn.TerraformProvider\"}}]")]
        public static Io.Cdktn.ImportableResource GenerateConfigForImport(Constructs.Construct scope, string importToId, string importFromId, Io.Cdktn.TerraformProvider? provider = null)
        {
            return InvokeStaticMethod<Io.Cdktn.ImportableResource>(typeof(stripe.DataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetrics), new System.Type[]{typeof(Constructs.Construct), typeof(string), typeof(string), typeof(Io.Cdktn.TerraformProvider)}, new object?[]{scope, importToId, importFromId, provider})!;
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
        = GetStaticProperty<string>(typeof(stripe.DataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetrics))!;

        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Id
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiProperty(name: "metrics", typeJson: "{\"fqn\":\"stripe.dataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetricsMetricsList\"}")]
        public virtual stripe.DataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetricsMetricsList Metrics
        {
            get => GetInstanceProperty<stripe.DataStripeMetronomeBillableMetrics.DataStripeMetronomeBillableMetricsMetricsList>()!;
        }
    }
}
