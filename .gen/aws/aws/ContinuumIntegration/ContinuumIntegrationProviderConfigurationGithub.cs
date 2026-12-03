using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    [JsiiByValue(fqn: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithub")]
    public class ContinuumIntegrationProviderConfigurationGithub : aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithub
    {
        private object? _authorization;

        /// <summary>authorization block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#authorization ContinuumIntegration#authorization}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "authorization", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithubAuthorization\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Authorization
        {
            get => _authorization;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithubAuthorization).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _authorization = value;
            }
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#organization_name ContinuumIntegration#organization_name}.</summary>
        [JsiiOptional]
        [JsiiProperty(name: "organizationName", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? OrganizationName
        {
            get;
            set;
        }
    }
}
