using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolFixedScale")]
    public class BatchPoolFixedScale : azurerm.BatchPool.IBatchPoolFixedScale
    {
        /// <summary>It determines what to do with a node and its running task(s) if the pool size is decreasing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#node_deallocation_method BatchPool#node_deallocation_method}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "nodeDeallocationMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? NodeDeallocationMethod
        {
            get;
            set;
        }

        /// <summary>The timeout for resize operations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#resize_timeout BatchPool#resize_timeout}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "resizeTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ResizeTimeout
        {
            get;
            set;
        }

        /// <summary>The number of nodes in the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_dedicated_nodes BatchPool#target_dedicated_nodes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "targetDedicatedNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TargetDedicatedNodes
        {
            get;
            set;
        }

        /// <summary>The number of low priority nodes in the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_low_priority_nodes BatchPool#target_low_priority_nodes}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "targetLowPriorityNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? TargetLowPriorityNodes
        {
            get;
            set;
        }
    }
}
