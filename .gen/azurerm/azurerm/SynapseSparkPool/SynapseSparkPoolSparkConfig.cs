using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseSparkPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.synapseSparkPool.SynapseSparkPoolSparkConfig")]
    public class SynapseSparkPoolSparkConfig : azurerm.SynapseSparkPool.ISynapseSparkPoolSparkConfig
    {
        /// <summary>The contents of a spark configuration.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#content SynapseSparkPool#content}
        /// </remarks>
        [JsiiProperty(name: "content", typeJson: "{\"primitive\":\"string\"}")]
        public string Content
        {
            get;
            set;
        }

        /// <summary>The name of the file where the spark configuration `content` will be stored.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_spark_pool#filename SynapseSparkPool#filename}
        /// </remarks>
        [JsiiProperty(name: "filename", typeJson: "{\"primitive\":\"string\"}")]
        public string Filename
        {
            get;
            set;
        }
    }
}
