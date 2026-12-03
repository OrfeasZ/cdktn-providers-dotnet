using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudGateway
{
    [JsiiByValue(fqn: "azurerm.springCloudGateway.SpringCloudGatewayLocalResponseCachePerInstance")]
    public class SpringCloudGatewayLocalResponseCachePerInstance : azurerm.SpringCloudGateway.ISpringCloudGatewayLocalResponseCachePerInstance
    {
        /// <summary>The maximum size of cache (10MB, 900KB, 1GB...) to determine if the cache needs to evict some entries.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#size SpringCloudGateway#size}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "size", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Size
        {
            get;
            set;
        }

        /// <summary>The time before a cached entry is expired (300s, 5m, 1h...).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#time_to_live SpringCloudGateway#time_to_live}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? TimeToLive
        {
            get;
            set;
        }
    }
}
