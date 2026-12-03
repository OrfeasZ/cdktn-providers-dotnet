using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SecurityCenterAssessment
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.securityCenterAssessment.SecurityCenterAssessmentStatus")]
    public class SecurityCenterAssessmentStatus : azurerm.SecurityCenterAssessment.ISecurityCenterAssessmentStatus
    {
        /// <summary>The programmatic code of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#code SecurityCenterAssessment#code}
        /// </remarks>
        [JsiiProperty(name: "code", typeJson: "{\"primitive\":\"string\"}")]
        public string Code
        {
            get;
            set;
        }

        /// <summary>The cause of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#cause SecurityCenterAssessment#cause}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "cause", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Cause
        {
            get;
            set;
        }

        /// <summary>The human readable description of the assessment status.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/security_center_assessment#description SecurityCenterAssessment#description}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "description", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Description
        {
            get;
            set;
        }
    }
}
