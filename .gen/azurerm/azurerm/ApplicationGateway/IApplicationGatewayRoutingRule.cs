using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    [JsiiInterface(nativeType: typeof(IApplicationGatewayRoutingRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayRoutingRule")]
    public interface IApplicationGatewayRoutingRule
    {
        /// <summary>The Name of the Backend Address Pool which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_address_pool_name ApplicationGateway#backend_address_pool_name}
        /// </remarks>
        [JsiiProperty(name: "backendAddressPoolName", typeJson: "{\"primitive\":\"string\"}")]
        string BackendAddressPoolName
        {
            get;
        }

        /// <summary>The Name of the Backend Settings which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_name ApplicationGateway#backend_name}
        /// </remarks>
        [JsiiProperty(name: "backendName", typeJson: "{\"primitive\":\"string\"}")]
        string BackendName
        {
            get;
        }

        /// <summary>The Name of the Listener which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#listener_name ApplicationGateway#listener_name}
        /// </remarks>
        [JsiiProperty(name: "listenerName", typeJson: "{\"primitive\":\"string\"}")]
        string ListenerName
        {
            get;
        }

        /// <summary>The Name of this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The routing rule priority, indicating the order in which rules are evaluated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#priority ApplicationGateway#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        double Priority
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IApplicationGatewayRoutingRule), fullyQualifiedName: "azurerm.applicationGateway.ApplicationGatewayRoutingRule")]
        internal sealed class _Proxy : DeputyBase, azurerm.ApplicationGateway.IApplicationGatewayRoutingRule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Name of the Backend Address Pool which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_address_pool_name ApplicationGateway#backend_address_pool_name}
            /// </remarks>
            [JsiiProperty(name: "backendAddressPoolName", typeJson: "{\"primitive\":\"string\"}")]
            public string BackendAddressPoolName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Name of the Backend Settings which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_name ApplicationGateway#backend_name}
            /// </remarks>
            [JsiiProperty(name: "backendName", typeJson: "{\"primitive\":\"string\"}")]
            public string BackendName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Name of the Listener which should be used for this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#listener_name ApplicationGateway#listener_name}
            /// </remarks>
            [JsiiProperty(name: "listenerName", typeJson: "{\"primitive\":\"string\"}")]
            public string ListenerName
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Name of this Routing Rule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The routing rule priority, indicating the order in which rules are evaluated.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#priority ApplicationGateway#priority}
            /// </remarks>
            [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
            public double Priority
            {
                get => GetInstanceProperty<double>()!;
            }
        }
    }
}
