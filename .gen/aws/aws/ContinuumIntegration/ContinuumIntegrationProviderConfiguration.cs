using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    [JsiiByValue(fqn: "aws.continuumIntegration.ContinuumIntegrationProviderConfiguration")]
    public class ContinuumIntegrationProviderConfiguration : aws.ContinuumIntegration.IContinuumIntegrationProviderConfiguration
    {
        private object? _github;

        /// <summary>github block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#github ContinuumIntegration#github}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithub" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "github", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGithub\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Github
        {
            get => _github;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithub[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGithub).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _github = value;
            }
        }

        private object? _gitlab;

        /// <summary>gitlab block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#gitlab ContinuumIntegration#gitlab}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGitlab" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "gitlab", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGitlab\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? Gitlab
        {
            get => _gitlab;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGitlab[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGitlab).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _gitlab = value;
            }
        }

        private object? _s3;

        /// <summary>s3 block.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#s3 ContinuumIntegration#s3}
        /// <para>Type union: either <see cref="Io.Cdktn.IResolvable" /> or (<see cref="aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationS3" />)[]</para>
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "s3", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.IResolvable\"},{\"collection\":{\"elementtype\":{\"fqn\":\"aws.continuumIntegration.ContinuumIntegrationProviderConfigurationS3\"},\"kind\":\"array\"}}]}}", isOptional: true)]
        public object? S3
        {
            get => _s3;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationS3[] cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            break;
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: {typeof(Io.Cdktn.IResolvable).FullName}, {typeof(aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationS3).FullName}[]; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _s3 = value;
            }
        }
    }
}
