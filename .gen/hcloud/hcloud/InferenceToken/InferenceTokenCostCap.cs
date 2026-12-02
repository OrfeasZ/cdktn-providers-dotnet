using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace hcloud.InferenceToken
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "hcloud.inferenceToken.InferenceTokenCostCap")]
    public class InferenceTokenCostCap : hcloud.InferenceToken.IInferenceTokenCostCap
    {
        /// <summary>Amount without VAT as a decimal string.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hetznercloud/hcloud/1.71.0/docs/resources/inference_token#net InferenceToken#net}
        /// </remarks>
        [JsiiProperty(name: "net", typeJson: "{\"primitive\":\"string\"}")]
        public string Net
        {
            get;
            set;
        }
    }
}
