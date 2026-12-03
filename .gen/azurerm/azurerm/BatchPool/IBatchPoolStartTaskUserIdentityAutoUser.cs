using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiInterface(nativeType: typeof(IBatchPoolStartTaskUserIdentityAutoUser), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskUserIdentityAutoUser")]
    public interface IBatchPoolStartTaskUserIdentityAutoUser
    {
        /// <summary>The elevation level of the user identity under which the start task runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#elevation_level BatchPool#elevation_level}
        /// </remarks>
        [JsiiProperty(name: "elevationLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ElevationLevel
        {
            get
            {
                return null;
            }
        }

        /// <summary>The scope of the user identity under which the start task runs.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#scope BatchPool#scope}
        /// </remarks>
        [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Scope
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IBatchPoolStartTaskUserIdentityAutoUser), fullyQualifiedName: "azurerm.batchPool.BatchPoolStartTaskUserIdentityAutoUser")]
        internal sealed class _Proxy : DeputyBase, azurerm.BatchPool.IBatchPoolStartTaskUserIdentityAutoUser
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The elevation level of the user identity under which the start task runs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#elevation_level BatchPool#elevation_level}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "elevationLevel", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ElevationLevel
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The scope of the user identity under which the start task runs.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#scope BatchPool#scope}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scope", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Scope
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
