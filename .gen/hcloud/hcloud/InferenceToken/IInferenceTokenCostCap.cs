using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace hcloud.InferenceToken
{
    [JsiiInterface(nativeType: typeof(IInferenceTokenCostCap), fullyQualifiedName: "hcloud.inferenceToken.InferenceTokenCostCap")]
    public interface IInferenceTokenCostCap
    {
        /// <summary>Amount without VAT as a decimal string.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hetznercloud/hcloud/1.71.0/docs/resources/inference_token#net InferenceToken#net}
        /// </remarks>
        [JsiiProperty(name: "net", typeJson: "{\"primitive\":\"string\"}")]
        string Net
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IInferenceTokenCostCap), fullyQualifiedName: "hcloud.inferenceToken.InferenceTokenCostCap")]
        internal sealed class _Proxy : DeputyBase, hcloud.InferenceToken.IInferenceTokenCostCap
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Amount without VAT as a decimal string.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hetznercloud/hcloud/1.71.0/docs/resources/inference_token#net InferenceToken#net}
            /// </remarks>
            [JsiiProperty(name: "net", typeJson: "{\"primitive\":\"string\"}")]
            public string Net
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
