using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolAutoScale), fullyQualifiedName: "azurerm.batchPool.BatchPoolAutoScale")]
    public interface IBatchPoolAutoScale
    {
        /// <summary>The autoscale formula that needs to be used for scaling the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#formula BatchPool#formula}
        /// </remarks>
        [JsiiProperty(name: "formula", typeJson: "{\"primitive\":\"string\"}")]
        string Formula
        {
            get;
        }

        /// <summary>The interval to wait before evaluating if the pool needs to be scaled.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#evaluation_interval BatchPool#evaluation_interval}
        /// </remarks>
        [JsiiProperty(name: "evaluationInterval", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EvaluationInterval
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolAutoScale), fullyQualifiedName: "azurerm.batchPool.BatchPoolAutoScale")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolAutoScale
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The autoscale formula that needs to be used for scaling the Batch pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#formula BatchPool#formula}
            /// </remarks>
            [JsiiProperty(name: "formula", typeJson: "{\"primitive\":\"string\"}")]
            public string Formula
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The interval to wait before evaluating if the pool needs to be scaled.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#evaluation_interval BatchPool#evaluation_interval}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "evaluationInterval", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EvaluationInterval
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
