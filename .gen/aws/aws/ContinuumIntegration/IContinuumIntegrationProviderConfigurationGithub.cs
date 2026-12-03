using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    [JsiiInterface(nativeType: typeof(IContinuumIntegrationProviderConfigurationGithub), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithub")]
    public interface IContinuumIntegrationProviderConfigurationGithub
    {
        /// <summary>authorization block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization ContinuumIntegration#authorization}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization" />)[]</para>
        /// </remarks>
        [JsiiProperty(name: "authorization", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? Authorization
        {
            get
            {
                return null;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#organization_name ContinuumIntegration#organization_name}.</summary>
        [JsiiProperty(name: "organizationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? OrganizationName
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IContinuumIntegrationProviderConfigurationGithub), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithub")]
        internal sealed class _Proxy : DeputyBase, aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithub
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>authorization block.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization ContinuumIntegration#authorization}
            /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "authorization", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization\"},\"kind\":\"array\"}}]}}", isOptional: true)]
            public object? Authorization
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#organization_name ContinuumIntegration#organization_name}.</summary>
            [JsiiOptional]
            [JsiiProperty(name: "organizationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? OrganizationName
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
