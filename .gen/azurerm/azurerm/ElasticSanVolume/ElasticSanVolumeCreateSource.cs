using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ElasticSanVolume
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.elasticSanVolume.ElasticSanVolumeCreateSource")]
    public class ElasticSanVolumeCreateSource : azurerm.ElasticSanVolume.IElasticSanVolumeCreateSource
    {
        /// <summary>The ID of the source to create the Elastic SAN Volume from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume#source_id ElasticSanVolume#source_id}
        /// </remarks>
        [JsiiProperty(name: "sourceId", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceId
        {
            get;
            set;
        }

        /// <summary>The type of the source to create the Elastic SAN Volume from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/elastic_san_volume#source_type ElasticSanVolume#source_type}
        /// </remarks>
        [JsiiProperty(name: "sourceType", typeJson: "{\"primitive\":\"string\"}")]
        public string SourceType
        {
            get;
            set;
        }
    }
}
