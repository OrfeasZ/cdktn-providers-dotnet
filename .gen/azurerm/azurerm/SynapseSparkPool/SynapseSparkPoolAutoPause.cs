using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseSparkPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.synapseSparkPool.SynapseSparkPoolAutoPause")]
    public class SynapseSparkPoolAutoPause : azurerm.SynapseSparkPool.ISynapseSparkPoolAutoPause
    {
        /// <summary>Number of minutes of idle time before the Spark Pool is automatically paused.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#delay_in_minutes SynapseSparkPool#delay_in_minutes}
        /// </remarks>
        [JsiiProperty(name: "delayInMinutes", typeJson: "{\"primitive\":\"number\"}")]
        public double DelayInMinutes
        {
            get;
            set;
        }
    }
}
