using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolUserAccountsLinuxUserConfiguration")]
    public class BatchPoolUserAccountsLinuxUserConfiguration : azurerm.BatchPool.IBatchPoolUserAccountsLinuxUserConfiguration
    {
        /// <summary>The user ID of the user account.</summary>
        /// <remarks>
        /// The <c>uid</c> and <c>gid</c> properties must be specified together or not at all. If not specified the underlying operating system picks the uid.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#gid BatchPool#gid}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "gid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Gid
        {
            get;
            set;
        }

        /// <summary>The SSH private key for the user account.</summary>
        /// <remarks>
        /// The private key must not be password protected. The private key is used to automatically configure asymmetric-key based authentication for SSH between nodes in a Linux pool when the pool's enableInterNodeCommunication property is true (it is ignored if enableInterNodeCommunication is false). It does this by placing the key pair into the user's .ssh directory. If not specified, password-less SSH is not configured between nodes (no modification of the user's .ssh directory is done).
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#ssh_private_key BatchPool#ssh_private_key}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "sshPrivateKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? SshPrivateKey
        {
            get;
            set;
        }

        /// <summary>The group ID for the user account.</summary>
        /// <remarks>
        /// The <c>uid</c> and <c>gid</c> properties must be specified together or not at all. If not specified the underlying operating system picks the gid.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#uid BatchPool#uid}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "uid", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        public double? Uid
        {
            get;
            set;
        }
    }
}
