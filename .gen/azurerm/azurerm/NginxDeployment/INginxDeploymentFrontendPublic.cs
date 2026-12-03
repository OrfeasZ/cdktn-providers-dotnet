using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.NginxDeployment
{
    [JsiiInterface(nativeType: typeof(INginxDeploymentFrontendPublic), fullyQualifiedName: "azurerm.nginxDeployment.NginxDeploymentFrontendPublic")]
    public interface INginxDeploymentFrontendPublic
    {
        /// <summary>A list of Public IP Resource IDs for this NGINX Deployment.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/nginx_deployment#ip_address NginxDeployment#ip_address}
        /// </remarks>
        [JsiiProperty(name: "ipAddress", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? IpAddress
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(INginxDeploymentFrontendPublic), fullyQualifiedName: "azurerm.nginxDeployment.NginxDeploymentFrontendPublic")]
        internal sealed class _Proxy : DeputyBase, azurerm.NginxDeployment.INginxDeploymentFrontendPublic
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of Public IP Resource IDs for this NGINX Deployment.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/nginx_deployment#ip_address NginxDeployment#ip_address}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "ipAddress", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? IpAddress
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
