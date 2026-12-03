using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolAutoScale")]
    public class BatchPoolAutoScale : azurerm.BatchPool.IBatchPoolAutoScale
    {
        /// <summary>The autoscale formula that needs to be used for scaling the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#formula BatchPool#formula}
        /// </remarks>
        [JsiiProperty(name: "formula", typeJson: "{\"primitive\":\"string\"}")]
        public string Formula
        {
            get;
            set;
        }

        /// <summary>The interval to wait before evaluating if the pool needs to be scaled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#evaluation_interval BatchPool#evaluation_interval}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "evaluationInterval", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EvaluationInterval
        {
            get;
            set;
        }
    }
}
