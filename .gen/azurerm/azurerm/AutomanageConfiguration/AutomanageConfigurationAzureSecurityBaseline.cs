using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.AutomanageConfiguration
{
    [JsiiByValue(fqn: "azurerm.automanageConfiguration.AutomanageConfigurationAzureSecurityBaseline")]
    public class AutomanageConfigurationAzureSecurityBaseline : azurerm.AutomanageConfiguration.IAutomanageConfigurationAzureSecurityBaseline
    {
        /// <summary>The assignment type of the azure security baseline.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/automanage_configuration#assignment_type AutomanageConfiguration#assignment_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "assignmentType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? AssignmentType
        {
            get;
            set;
        }
    }
}
