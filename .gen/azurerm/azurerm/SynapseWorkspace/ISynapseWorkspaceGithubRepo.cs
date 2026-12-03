using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SynapseWorkspace
{
    [JsiiInterface(nativeType: typeof(ISynapseWorkspaceGithubRepo), fullyQualifiedName: "azurerm.synapseWorkspace.SynapseWorkspaceGithubRepo")]
    public interface ISynapseWorkspaceGithubRepo
    {
        /// <summary>The GitHub account name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#account_name SynapseWorkspace#account_name}
        /// </remarks>
        [JsiiProperty(name: "accountName", typeJson: "{\"primitive\":\"string\"}")]
        string AccountName
        {
            get;
        }

        /// <summary>The collaboration branch of the repository to get code from.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#branch_name SynapseWorkspace#branch_name}
        /// </remarks>
        [JsiiProperty(name: "branchName", typeJson: "{\"primitive\":\"string\"}")]
        string BranchName
        {
            get;
        }

        /// <summary>The name of the git repository.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#repository_name SynapseWorkspace#repository_name}
        /// </remarks>
        [JsiiProperty(name: "repositoryName", typeJson: "{\"primitive\":\"string\"}")]
        string RepositoryName
        {
            get;
        }

        /// <summary>The root folder within the repository. Set to `/` for the top level.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#root_folder SynapseWorkspace#root_folder}
        /// </remarks>
        [JsiiProperty(name: "rootFolder", typeJson: "{\"primitive\":\"string\"}")]
        string RootFolder
        {
            get;
        }

        /// <summary>The GitHub Enterprise host name. For example: `https://github.&lt;mydomain&gt;.com`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#git_url SynapseWorkspace#git_url}
        /// </remarks>
        [JsiiProperty(name: "gitUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? GitUrl
        {
            get
            {
                return null;
            }
        }

        /// <summary>The last commit ID.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#last_commit_id SynapseWorkspace#last_commit_id}
        /// </remarks>
        [JsiiProperty(name: "lastCommitId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? LastCommitId
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISynapseWorkspaceGithubRepo), fullyQualifiedName: "azurerm.synapseWorkspace.SynapseWorkspaceGithubRepo")]
        internal sealed class _Proxy : DeputyBase, azurerm.SynapseWorkspace.ISynapseWorkspaceGithubRepo
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The GitHub account name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#account_name SynapseWorkspace#account_name}
            /// </remarks>
            [JsiiProperty(name: "accountName", typeJson: "{\"primitive\":\"string\"}")]
            public string AccountName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The collaboration branch of the repository to get code from.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#branch_name SynapseWorkspace#branch_name}
            /// </remarks>
            [JsiiProperty(name: "branchName", typeJson: "{\"primitive\":\"string\"}")]
            public string BranchName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The name of the git repository.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#repository_name SynapseWorkspace#repository_name}
            /// </remarks>
            [JsiiProperty(name: "repositoryName", typeJson: "{\"primitive\":\"string\"}")]
            public string RepositoryName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The root folder within the repository. Set to `/` for the top level.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#root_folder SynapseWorkspace#root_folder}
            /// </remarks>
            [JsiiProperty(name: "rootFolder", typeJson: "{\"primitive\":\"string\"}")]
            public string RootFolder
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The GitHub Enterprise host name. For example: `https://github.&lt;mydomain&gt;.com`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#git_url SynapseWorkspace#git_url}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "gitUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? GitUrl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The last commit ID.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/synapse_workspace#last_commit_id SynapseWorkspace#last_commit_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lastCommitId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? LastCommitId
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
