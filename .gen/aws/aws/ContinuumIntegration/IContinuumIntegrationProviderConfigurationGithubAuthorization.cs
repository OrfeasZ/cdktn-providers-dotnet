using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    [JsiiInterface(nativeType: typeof(IContinuumIntegrationProviderConfigurationGithubAuthorization), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization")]
    public interface IContinuumIntegrationProviderConfigurationGithubAuthorization
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization_code ContinuumIntegration#authorization_code}.</summary>
        [JsiiProperty(name: "authorizationCode", typeJson: "{\"primitive\":\"string\"}")]
        string AuthorizationCode
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#state ContinuumIntegration#state}.</summary>
        [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
        string State
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#redirect_url ContinuumIntegration#redirect_url}.</summary>
        [JsiiProperty(name: "redirectUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RedirectUrl
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContinuumIntegrationProviderConfigurationGithubAuthorization), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization")]
        internal sealed class _Proxy : DeputyBase, aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization_code ContinuumIntegration#authorization_code}.</summary>
            [JsiiProperty(name: "authorizationCode", typeJson: "{\"primitive\":\"string\"}")]
            public string AuthorizationCode
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#state ContinuumIntegration#state}.</summary>
            [JsiiProperty(name: "state", typeJson: "{\"primitive\":\"string\"}")]
            public string State
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#redirect_url ContinuumIntegration#redirect_url}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "redirectUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RedirectUrl
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
