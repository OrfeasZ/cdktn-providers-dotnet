using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization")]
    public class ContinuumIntegrationProviderConfigurationGithubAuthorization : aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization_code ContinuumIntegration#authorization_code}.</summary>
        [JsiiProperty(name: "authorizationCode", typeJson: "{\"primitive\":\"string\"}")]
        public string AuthorizationCode
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#state ContinuumIntegration#state}.</summary>
        [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
        public string State
        {
            get;
            set;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#redirect_url ContinuumIntegration#redirect_url}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "redirectUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? RedirectUrl
        {
            get;
            set;
        }
    }
}
