using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ServiceFabricCluster
{
    [JsiiInterface(nativeType: typeof(IServiceFabricClusterClientCertificateThumbprint), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterClientCertificateThumbprint")]
    public interface IServiceFabricClusterClientCertificateThumbprint
    {
        /// <summary>Whether the Client Certificate has Admin Access to the cluster.</summary>
        /// <remarks>
        /// Non-admin clients can only perform read-only operations on the cluster.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_admin ServiceFabricCluster#is_admin}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isAdmin", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object IsAdmin
        {
            get;
        }

        /// <summary>The Thumbprint associated with the Client Certificate.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#thumbprint ServiceFabricCluster#thumbprint}
        /// </remarks>
        [JsiiProperty(name: "thumbprint", typeJson: "{\"primitive\":\"string\"}")]
        string Thumbprint
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IServiceFabricClusterClientCertificateThumbprint), fullyQualifiedName: "azurerm.serviceFabricCluster.ServiceFabricClusterClientCertificateThumbprint")]
        internal sealed class _Proxy : DeputyBase, azurerm.ServiceFabricCluster.IServiceFabricClusterClientCertificateThumbprint
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether the Client Certificate has Admin Access to the cluster.</summary>
            /// <remarks>
            /// Non-admin clients can only perform read-only operations on the cluster.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#is_admin ServiceFabricCluster#is_admin}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "isAdmin", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object IsAdmin
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The Thumbprint associated with the Client Certificate.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/service_fabric_cluster#thumbprint ServiceFabricCluster#thumbprint}
            /// </remarks>
            [JsiiProperty(name: "thumbprint", typeJson: "{\"primitive\":\"string\"}")]
            public string Thumbprint
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
