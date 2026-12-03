using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.KubernetesFluxConfiguration
{
    [JsiiInterface(nativeType: typeof(IKubernetesFluxConfigurationGitRepository), fullyQualifiedName: "azurerm.kubernetesFluxConfiguration.KubernetesFluxConfigurationGitRepository")]
    public interface IKubernetesFluxConfigurationGitRepository
    {
        /// <summary>The source reference type for the GitRepository object.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#reference_type KubernetesFluxConfiguration#reference_type}
        /// </remarks>
        [JsiiProperty(name: "referenceType", typeJson: "{\"primitive\":\"string\"}")]
        string ReferenceType
        {
            get;
        }

        /// <summary>The source reference value for the GitRepository object.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#reference_value KubernetesFluxConfiguration#reference_value}
        /// </remarks>
        [JsiiProperty(name: "referenceValue", typeJson: "{\"primitive\":\"string\"}")]
        string ReferenceValue
        {
            get;
        }

        /// <summary>The URL to sync for the flux configuration git repository. It must start with `http://`, `https://`, `git@` or `ssh://`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#url KubernetesFluxConfiguration#url}
        /// </remarks>
        [JsiiProperty(name: "url", typeJson: "{\"primitive\":\"string\"}")]
        string Url
        {
            get;
        }

        /// <summary>The Base64-encoded HTTPS certificate authority contents used to access git private git repositories over HTTPS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_ca_cert_base64 KubernetesFluxConfiguration#https_ca_cert_base64}
        /// </remarks>
        [JsiiProperty(name: "httpsCaCertBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpsCaCertBase64
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Base64-encoded HTTPS personal access token or password that will be used to access the repository.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_key_base64 KubernetesFluxConfiguration#https_key_base64}
        /// </remarks>
        [JsiiProperty(name: "httpsKeyBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpsKeyBase64
        {
            get
            {
                return null;
            }
        }

        /// <summary>The plaintext HTTPS username used to access private git repositories over HTTPS.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_user KubernetesFluxConfiguration#https_user}
        /// </remarks>
        [JsiiProperty(name: "httpsUser", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? HttpsUser
        {
            get
            {
                return null;
            }
        }

        /// <summary>The name of a local secret on the Kubernetes cluster to use as the authentication secret rather than the managed or user-provided configuration secrets.</summary>
        /// <remarks>
        /// It can contain only lowercase letters, numbers, and hyphens (-). It must start and end with a lowercase letter or number.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#local_auth_reference KubernetesFluxConfiguration#local_auth_reference}
        /// </remarks>
        [JsiiProperty(name: "localAuthReference", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? LocalAuthReference
        {
            get
            {
                return null;
            }
        }

        /// <summary>The OIDC provider used for workload identity federation authentication against git repositories.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#provider KubernetesFluxConfiguration#provider}
        /// </remarks>
        [JsiiProperty(name: "provider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Provider
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Base64-encoded known_hosts value containing public SSH keys required to access private git repositories over SSH.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#ssh_known_hosts_base64 KubernetesFluxConfiguration#ssh_known_hosts_base64}
        /// </remarks>
        [JsiiProperty(name: "sshKnownHostsBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SshKnownHostsBase64
        {
            get
            {
                return null;
            }
        }

        /// <summary>The Base64-encoded SSH private key in PEM format.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#ssh_private_key_base64 KubernetesFluxConfiguration#ssh_private_key_base64}
        /// </remarks>
        [JsiiProperty(name: "sshPrivateKeyBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? SshPrivateKeyBase64
        {
            get
            {
                return null;
            }
        }

        /// <summary>The interval at which to re-reconcile the cluster git repository source with the remote.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#sync_interval_in_seconds KubernetesFluxConfiguration#sync_interval_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "syncIntervalInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? SyncIntervalInSeconds
        {
            get
            {
                return null;
            }
        }

        /// <summary>The maximum time to attempt to reconcile the cluster git repository source with the remote.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#timeout_in_seconds KubernetesFluxConfiguration#timeout_in_seconds}
        /// </remarks>
        [JsiiProperty(name: "timeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? TimeoutInSeconds
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IKubernetesFluxConfigurationGitRepository), fullyQualifiedName: "azurerm.kubernetesFluxConfiguration.KubernetesFluxConfigurationGitRepository")]
        internal sealed class _Proxy : DeputyBase, azurerm.KubernetesFluxConfiguration.IKubernetesFluxConfigurationGitRepository
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The source reference type for the GitRepository object.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#reference_type KubernetesFluxConfiguration#reference_type}
            /// </remarks>
            [JsiiProperty(name: "referenceType", typeJson: "{\"primitive\":\"string\"}")]
            public string ReferenceType
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The source reference value for the GitRepository object.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#reference_value KubernetesFluxConfiguration#reference_value}
            /// </remarks>
            [JsiiProperty(name: "referenceValue", typeJson: "{\"primitive\":\"string\"}")]
            public string ReferenceValue
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The URL to sync for the flux configuration git repository. It must start with `http://`, `https://`, `git@` or `ssh://`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#url KubernetesFluxConfiguration#url}
            /// </remarks>
            [JsiiProperty(name: "url", typeJson: "{\"primitive\":\"string\"}")]
            public string Url
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Base64-encoded HTTPS certificate authority contents used to access git private git repositories over HTTPS.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_ca_cert_base64 KubernetesFluxConfiguration#https_ca_cert_base64}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpsCaCertBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpsCaCertBase64
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Base64-encoded HTTPS personal access token or password that will be used to access the repository.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_key_base64 KubernetesFluxConfiguration#https_key_base64}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpsKeyBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpsKeyBase64
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The plaintext HTTPS username used to access private git repositories over HTTPS.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#https_user KubernetesFluxConfiguration#https_user}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "httpsUser", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? HttpsUser
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The name of a local secret on the Kubernetes cluster to use as the authentication secret rather than the managed or user-provided configuration secrets.</summary>
            /// <remarks>
            /// It can contain only lowercase letters, numbers, and hyphens (-). It must start and end with a lowercase letter or number.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#local_auth_reference KubernetesFluxConfiguration#local_auth_reference}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "localAuthReference", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? LocalAuthReference
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The OIDC provider used for workload identity federation authentication against git repositories.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#provider KubernetesFluxConfiguration#provider}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Provider
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Base64-encoded known_hosts value containing public SSH keys required to access private git repositories over SSH.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#ssh_known_hosts_base64 KubernetesFluxConfiguration#ssh_known_hosts_base64}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sshKnownHostsBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SshKnownHostsBase64
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The Base64-encoded SSH private key in PEM format.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#ssh_private_key_base64 KubernetesFluxConfiguration#ssh_private_key_base64}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "sshPrivateKeyBase64", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? SshPrivateKeyBase64
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The interval at which to re-reconcile the cluster git repository source with the remote.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#sync_interval_in_seconds KubernetesFluxConfiguration#sync_interval_in_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "syncIntervalInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? SyncIntervalInSeconds
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The maximum time to attempt to reconcile the cluster git repository source with the remote.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/kubernetes_flux_configuration#timeout_in_seconds KubernetesFluxConfiguration#timeout_in_seconds}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "timeoutInSeconds", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? TimeoutInSeconds
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
