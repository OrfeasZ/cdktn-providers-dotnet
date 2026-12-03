using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ResourceProviderRegistration
{
    [JsiiInterface(nativeType: typeof(IResourceProviderRegistrationFeature), fullyQualifiedName: "azurerm.resourceProviderRegistration.ResourceProviderRegistrationFeature")]
    public interface IResourceProviderRegistrationFeature
    {
        /// <summary>The name of the feature to register.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_provider_registration#name ResourceProviderRegistration#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>Whether this feature should be Registered or Unregistered.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_provider_registration#registered ResourceProviderRegistration#registered}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "registered", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Registered
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IResourceProviderRegistrationFeature), fullyQualifiedName: "azurerm.resourceProviderRegistration.ResourceProviderRegistrationFeature")]
        internal sealed class _Proxy : DeputyBase, azurerm.ResourceProviderRegistration.IResourceProviderRegistrationFeature
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the feature to register.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_provider_registration#name ResourceProviderRegistration#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether this feature should be Registered or Unregistered.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/resource_provider_registration#registered ResourceProviderRegistration#registered}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "registered", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Registered
            {
                get => GetInstanceProperty<object>()!;
            }
        }
    }
}
