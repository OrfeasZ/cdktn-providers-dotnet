using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomanageConfiguration
{
    [JsiiInterface(nativeType: typeof(IAutomanageConfigurationAzureSecurityBaseline), fullyQualifiedName: "azurerm.automanageConfiguration.AutomanageConfigurationAzureSecurityBaseline")]
    public interface IAutomanageConfigurationAzureSecurityBaseline
    {
        /// <summary>The assignment type of the azure security baseline.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#assignment_type AutomanageConfiguration#assignment_type}
        /// </remarks>
        [JsiiProperty(name: "assignmentType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? AssignmentType
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IAutomanageConfigurationAzureSecurityBaseline), fullyQualifiedName: "azurerm.automanageConfiguration.AutomanageConfigurationAzureSecurityBaseline")]
        internal sealed class _Proxy : DeputyBase, azurerm.AutomanageConfiguration.IAutomanageConfigurationAzureSecurityBaseline
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The assignment type of the azure security baseline.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#assignment_type AutomanageConfiguration#assignment_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "assignmentType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? AssignmentType
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
