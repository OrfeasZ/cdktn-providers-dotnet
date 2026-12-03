using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolFixedScale), fullyQualifiedName: "azurerm.batchPool.BatchPoolFixedScale")]
    public interface IBatchPoolFixedScale
    {
        /// <summary>It determines what to do with a node and its running task(s) if the pool size is decreasing.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#node_deallocation_method BatchPool#node_deallocation_method}
        /// </remarks>
        [JsiiProperty(name: "nodeDeallocationMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? NodeDeallocationMethod
        {
            get
            {
                return null;
            }
        }

        /// <summary>The timeout for resize operations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#resize_timeout BatchPool#resize_timeout}
        /// </remarks>
        [JsiiProperty(name: "resizeTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ResizeTimeout
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of nodes in the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_dedicated_nodes BatchPool#target_dedicated_nodes}
        /// </remarks>
        [JsiiProperty(name: "targetDedicatedNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TargetDedicatedNodes
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of low priority nodes in the Batch pool.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_low_priority_nodes BatchPool#target_low_priority_nodes}
        /// </remarks>
        [JsiiProperty(name: "targetLowPriorityNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TargetLowPriorityNodes
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolFixedScale), fullyQualifiedName: "azurerm.batchPool.BatchPoolFixedScale")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolFixedScale
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>It determines what to do with a node and its running task(s) if the pool size is decreasing.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#node_deallocation_method BatchPool#node_deallocation_method}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "nodeDeallocationMethod", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? NodeDeallocationMethod
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The timeout for resize operations.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#resize_timeout BatchPool#resize_timeout}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "resizeTimeout", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ResizeTimeout
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The number of nodes in the Batch pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_dedicated_nodes BatchPool#target_dedicated_nodes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "targetDedicatedNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? TargetDedicatedNodes
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of low priority nodes in the Batch pool.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#target_low_priority_nodes BatchPool#target_low_priority_nodes}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "targetLowPriorityNodes", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? TargetLowPriorityNodes
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
