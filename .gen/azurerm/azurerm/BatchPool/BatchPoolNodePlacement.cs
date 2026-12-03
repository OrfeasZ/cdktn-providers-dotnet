using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolNodePlacement")]
    public class BatchPoolNodePlacement : azurerm.BatchPool.IBatchPoolNodePlacement
    {
        /// <summary>The placement policy for allocating nodes in the pool.</summary>
        /// <remarks>
        /// <c>Regional</c>: All nodes in the pool will be allocated in the same region; <c>Zonal</c>: Nodes in the pool will be spread across different zones with the best effort balancing.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#policy BatchPool#policy}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "policy", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Policy
        {
            get;
            set;
        }
    }
}
