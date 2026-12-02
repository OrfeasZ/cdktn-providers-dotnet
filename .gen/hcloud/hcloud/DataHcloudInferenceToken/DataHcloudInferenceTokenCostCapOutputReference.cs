using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace hcloud.DataHcloudInferenceToken
{
    [JsiiClass(nativeType: typeof(hcloud.DataHcloudInferenceToken.DataHcloudInferenceTokenCostCapOutputReference), fullyQualifiedName: "hcloud.dataHcloudInferenceToken.DataHcloudInferenceTokenCostCapOutputReference", parametersJson: "[{\"docs\":{\"summary\":\"The parent resource.\"},\"name\":\"terraformResource\",\"type\":{\"fqn\":\"cdktn.IInterpolatingParent\"}},{\"docs\":{\"summary\":\"The attribute on the parent resource this class is referencing.\"},\"name\":\"terraformAttribute\",\"type\":{\"primitive\":\"string\"}}]")]
    public class DataHcloudInferenceTokenCostCapOutputReference : Io.Cdktn.ComplexObject
    {
        /// <param name="terraformResource">The parent resource.</param>
        /// <param name="terraformAttribute">The attribute on the parent resource this class is referencing.</param>
        public DataHcloudInferenceTokenCostCapOutputReference(Io.Cdktn.IInterpolatingParent terraformResource, string terraformAttribute): base(_MakeDeputyProps(terraformResource, terraformAttribute))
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
        protected DataHcloudInferenceTokenCostCapOutputReference(ByRefValue reference): base(reference)
        {
        }

        /// <summary>Used by jsii to construct an instance of this class from DeputyProps</summary>
        /// <param name="props">The deputy props</param>
        [System.ComponentModel.EditorBrowsable(System.ComponentModel.EditorBrowsableState.Never)]
        protected DataHcloudInferenceTokenCostCapOutputReference(DeputyProps props): base(props)
        {
        }

        [JsiiProperty(name: "net", typeJson: "{\"primitive\":\"string\"}")]
        public virtual string Net
        {
            get => GetInstanceProperty<string>()!;
        }

        [JsiiOptional]
        [JsiiProperty(name: "internalValue", typeJson: "{\"fqn\":\"hcloud.dataHcloudInferenceToken.DataHcloudInferenceTokenCostCap\"}", isOptional: true)]
        public virtual hcloud.DataHcloudInferenceToken.IDataHcloudInferenceTokenCostCap? InternalValue
        {
            get => GetInstanceProperty<hcloud.DataHcloudInferenceToken.IDataHcloudInferenceTokenCostCap?>();
            set => SetInstanceProperty(value);
        }
    }
}
