using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NginxDeployment
{
    [JsiiInterface(nativeType: typeof(INginxDeploymentNetworkInterface), fullyQualifiedName: "azurerm.nginxDeployment.NginxDeploymentNetworkInterface")]
    public interface INginxDeploymentNetworkInterface
    {
        /// <summary>The Subnet Resource ID for this NGINX Deployment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/nginx_deployment#subnet_id NginxDeployment#subnet_id}
        /// </remarks>
        [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}")]
        string SubnetId
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(INginxDeploymentNetworkInterface), fullyQualifiedName: "azurerm.nginxDeployment.NginxDeploymentNetworkInterface")]
        internal sealed class _Proxy : DeputyBase, azurerm.NginxDeployment.INginxDeploymentNetworkInterface
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Subnet Resource ID for this NGINX Deployment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/nginx_deployment#subnet_id NginxDeployment#subnet_id}
            /// </remarks>
            [JsiiProperty(name: "subnetId", typeJson: "{\"primitive\":\"string\"}")]
            public string SubnetId
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
