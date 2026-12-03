using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.BatchPool
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.batchPool.BatchPoolUserAccountsWindowsUserConfiguration")]
    public class BatchPoolUserAccountsWindowsUserConfiguration : azurerm.BatchPool.IBatchPoolUserAccountsWindowsUserConfiguration
    {
        /// <summary>The login mode for the user.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/batch_pool#login_mode BatchPool#login_mode}
        /// </remarks>
        [JsiiProperty(name: "loginMode", typeJson: "{\"primitive\":\"string\"}")]
        public string LoginMode
        {
            get;
            set;
        }
    }
}
