using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerRegistryTokenPassword
{
    [JsiiInterface(nativeType: typeof(IContainerRegistryTokenPasswordPassword1), fullyQualifiedName: "azurerm.containerRegistryTokenPassword.ContainerRegistryTokenPasswordPassword1")]
    public interface IContainerRegistryTokenPasswordPassword1
    {
        /// <summary>The expiration date of the password in RFC3339 format. If not specified, the password never expires.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_token_password#expiry ContainerRegistryTokenPassword#expiry}
        /// </remarks>
        [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Expiry
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerRegistryTokenPasswordPassword1), fullyQualifiedName: "azurerm.containerRegistryTokenPassword.ContainerRegistryTokenPasswordPassword1")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerRegistryTokenPassword.IContainerRegistryTokenPasswordPassword1
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The expiration date of the password in RFC3339 format. If not specified, the password never expires.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_registry_token_password#expiry ContainerRegistryTokenPassword#expiry}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "expiry", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Expiry
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
