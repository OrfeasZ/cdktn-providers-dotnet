using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace aws.ContinuumIntegration
{
    [JsiiInterface(nativeType: typeof(IContinuumIntegrationProviderConfigurationGitlab), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGitlab")]
    public interface IContinuumIntegrationProviderConfigurationGitlab
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#access_token ContinuumIntegration#access_token}.</summary>
        [JsiiProperty(name: "accessToken", typeJson: "{\"primitive\":\"string\"}")]
        string AccessToken
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#instance_url ContinuumIntegration#instance_url}.</summary>
        [JsiiProperty(name: "instanceUrl", typeJson: "{\"primitive\":\"string\"}")]
        string InstanceUrl
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#target_path ContinuumIntegration#target_path}.</summary>
        [JsiiProperty(name: "targetPath", typeJson: "{\"primitive\":\"string\"}")]
        string TargetPath
        {
            get;
        }

        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#target_type ContinuumIntegration#target_type}.</summary>
        [JsiiProperty(name: "targetType", typeJson: "{\"primitive\":\"string\"}")]
        string TargetType
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IContinuumIntegrationProviderConfigurationGitlab), fullyQualifiedName: "aws.continuumIntegration.ContinuumIntegrationProviderConfigurationGitlab")]
        internal sealed class _Proxy : DeputyBase, aws.ContinuumIntegration.IContinuumIntegrationProviderConfigurationGitlab
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#access_token ContinuumIntegration#access_token}.</summary>
            [JsiiProperty(name: "accessToken", typeJson: "{\"primitive\":\"string\"}")]
            public string AccessToken
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#instance_url ContinuumIntegration#instance_url}.</summary>
            [JsiiProperty(name: "instanceUrl", typeJson: "{\"primitive\":\"string\"}")]
            public string InstanceUrl
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#target_path ContinuumIntegration#target_path}.</summary>
            [JsiiProperty(name: "targetPath", typeJson: "{\"primitive\":\"string\"}")]
            public string TargetPath
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/aws/6.75.0/docs/resources/continuum_integration#target_type ContinuumIntegration#target_type}.</summary>
            [JsiiProperty(name: "targetType", typeJson: "{\"primitive\":\"string\"}")]
            public string TargetType
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
