using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SpringCloudGateway
{
    [JsiiInterface(nativeType: typeof(ISpringCloudGatewayLocalResponseCachePerInstance), fullyQualifiedName: "azurerm.springCloudGateway.SpringCloudGatewayLocalResponseCachePerInstance")]
    public interface ISpringCloudGatewayLocalResponseCachePerInstance
    {
        /// <summary>The maximum size of cache (10MB, 900KB, 1GB...) to determine if the cache needs to evict some entries.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#size SpringCloudGateway#size}
        /// </remarks>
        [JsiiProperty(name: "size", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Size
        {
            get
            {
                return null;
            }
        }

        /// <summary>The time before a cached entry is expired (300s, 5m, 1h...).</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#time_to_live SpringCloudGateway#time_to_live}
        /// </remarks>
        [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TimeToLive
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISpringCloudGatewayLocalResponseCachePerInstance), fullyQualifiedName: "azurerm.springCloudGateway.SpringCloudGatewayLocalResponseCachePerInstance")]
        internal sealed class _Proxy : DeputyBase, azurerm.SpringCloudGateway.ISpringCloudGatewayLocalResponseCachePerInstance
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The maximum size of cache (10MB, 900KB, 1GB...) to determine if the cache needs to evict some entries.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#size SpringCloudGateway#size}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "size", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Size
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The time before a cached entry is expired (300s, 5m, 1h...).</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/spring_cloud_gateway#time_to_live SpringCloudGateway#time_to_live}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeToLive", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TimeToLive
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
