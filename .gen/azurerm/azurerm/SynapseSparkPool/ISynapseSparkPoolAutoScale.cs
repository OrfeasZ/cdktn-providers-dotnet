using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseSparkPool
{
    [JsiiInterface(nativeType: typeof(ISynapseSparkPoolAutoScale), fullyQualifiedName: "azurerm.synapseSparkPool.SynapseSparkPoolAutoScale")]
    public interface ISynapseSparkPoolAutoScale
    {
        /// <summary>The maximum number of nodes the Spark Pool can support.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#max_node_count SynapseSparkPool#max_node_count}
        /// </remarks>
        [JsiiProperty(name: "maxNodeCount", typeJson: "{\"primitive\":\"number\"}")]
        double MaxNodeCount
        {
            get;
        }

        /// <summary>The minimum number of nodes the Spark Pool can support.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#min_node_count SynapseSparkPool#min_node_count}
        /// </remarks>
        [JsiiProperty(name: "minNodeCount", typeJson: "{\"primitive\":\"number\"}")]
        double MinNodeCount
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISynapseSparkPoolAutoScale), fullyQualifiedName: "azurerm.synapseSparkPool.SynapseSparkPoolAutoScale")]
        internal sealed class _Proxy : DeputyBase, azurerm.SynapseSparkPool.ISynapseSparkPoolAutoScale
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The maximum number of nodes the Spark Pool can support.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#max_node_count SynapseSparkPool#max_node_count}
            /// </remarks>
            [JsiiProperty(name: "maxNodeCount", typeJson: "{\"primitive\":\"number\"}")]
            public double MaxNodeCount
            {
                get => GetInstanceProperty<double>()!;
            }

            /// <summary>The minimum number of nodes the Spark Pool can support.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#min_node_count SynapseSparkPool#min_node_count}
            /// </remarks>
            [JsiiProperty(name: "minNodeCount", typeJson: "{\"primitive\":\"number\"}")]
            public double MinNodeCount
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
