using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationInsightsWorkbook
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationInsightsWorkbook.ApplicationInsightsWorkbookIdentity")]
    public class ApplicationInsightsWorkbookIdentity : azurerm.ApplicationInsightsWorkbook.IApplicationInsightsWorkbookIdentity
    {
        /// <summary>The type of Managed Service Identity to configure on this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_insights_workbook#type ApplicationInsightsWorkbook#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}")]
        public string Type
        {
            get;
            set;
        }

        /// <summary>A set of User Assigned Managed Identity IDs to assign to this resource.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_insights_workbook#identity_ids ApplicationInsightsWorkbook#identity_ids}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "identityIds", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? IdentityIds
        {
            get;
            set;
        }
    }
}
