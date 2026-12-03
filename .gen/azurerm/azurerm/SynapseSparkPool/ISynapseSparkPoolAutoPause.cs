using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseSparkPool
{
    [JsiiInterface(nativeType: typeof(ISynapseSparkPoolAutoPause), fullyQualifiedName: "azurerm.synapseSparkPool.SynapseSparkPoolAutoPause")]
    public interface ISynapseSparkPoolAutoPause
    {
        /// <summary>Number of minutes of idle time before the Spark Pool is automatically paused.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#delay_in_minutes SynapseSparkPool#delay_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "delayInMinutes", typeJson: "{\"primitive\":\"number\"}")]
        double DelayInMinutes
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISynapseSparkPoolAutoPause), fullyQualifiedName: "azurerm.synapseSparkPool.SynapseSparkPoolAutoPause")]
        internal sealed class _Proxy : DeputyBase, azurerm.SynapseSparkPool.ISynapseSparkPoolAutoPause
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Number of minutes of idle time before the Spark Pool is automatically paused.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#delay_in_minutes SynapseSparkPool#delay_in_minutes}
            /// </remarks>
            [JsiiProperty(name: "delayInMinutes", typeJson: "{\"primitive\":\"number\"}")]
            public double DelayInMinutes
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
