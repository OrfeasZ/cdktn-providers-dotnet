using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ContainerApp
{
    [JsiiInterface(nativeType: typeof(IContainerAppTemplateHttpScaleRuleAuthentication), fullyQualifiedName: "azurerm.containerApp.ContainerAppTemplateHttpScaleRuleAuthentication")]
    public interface IContainerAppTemplateHttpScaleRuleAuthentication
    {
        /// <summary>The name of the Container App Secret to use for this Scale Rule Authentication.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#secret_name ContainerApp#secret_name}
        /// </remarks>
        [JsiiProperty(name: "secretName", typeJson: "{\"primitive\":\"string\"}")]
        string SecretName
        {
            get;
        }

        /// <summary>The Trigger Parameter name to supply the value retrieved from the `secret_name`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#trigger_parameter ContainerApp#trigger_parameter}
        /// </remarks>
        [JsiiProperty(name: "triggerParameter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? TriggerParameter
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContainerAppTemplateHttpScaleRuleAuthentication), fullyQualifiedName: "azurerm.containerApp.ContainerAppTemplateHttpScaleRuleAuthentication")]
        internal sealed class _Proxy : DeputyBase, azurerm.ContainerApp.IContainerAppTemplateHttpScaleRuleAuthentication
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the Container App Secret to use for this Scale Rule Authentication.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#secret_name ContainerApp#secret_name}
            /// </remarks>
            [JsiiProperty(name: "secretName", typeJson: "{\"primitive\":\"string\"}")]
            public string SecretName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Trigger Parameter name to supply the value retrieved from the `secret_name`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/container_app#trigger_parameter ContainerApp#trigger_parameter}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "triggerParameter", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? TriggerParameter
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
