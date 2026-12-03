using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolStartTaskUserIdentityAutoUser")]
    public class BatchPoolStartTaskUserIdentityAutoUser : azurerm.BatchPool.IBatchPoolStartTaskUserIdentityAutoUser
    {
        /// <summary>The elevation level of the user identity under which the start task runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#elevation_level BatchPool#elevation_level}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "elevationLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? ElevationLevel
        {
            get;
            set;
        }

        /// <summary>The scope of the user identity under which the start task runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#scope BatchPool#scope}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Scope
        {
            get;
            set;
        }
    }
}
