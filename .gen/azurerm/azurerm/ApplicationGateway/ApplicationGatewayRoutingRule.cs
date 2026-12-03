using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.ApplicationGateway
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.applicationGateway.ApplicationGatewayRoutingRule")]
    public class ApplicationGatewayRoutingRule : azurerm.ApplicationGateway.IApplicationGatewayRoutingRule
    {
        /// <summary>The Name of the Backend Address Pool which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_address_pool_name ApplicationGateway#backend_address_pool_name}
        /// </remarks>
        [JsiiProperty(name: "backendAddressPoolName", typeJson: "{\"primitive\":\"string\"}")]
        public string BackendAddressPoolName
        {
            get;
            set;
        }

        /// <summary>The Name of the Backend Settings which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#backend_name ApplicationGateway#backend_name}
        /// </remarks>
        [JsiiProperty(name: "backendName", typeJson: "{\"primitive\":\"string\"}")]
        public string BackendName
        {
            get;
            set;
        }

        /// <summary>The Name of the Listener which should be used for this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#listener_name ApplicationGateway#listener_name}
        /// </remarks>
        [JsiiProperty(name: "listenerName", typeJson: "{\"primitive\":\"string\"}")]
        public string ListenerName
        {
            get;
            set;
        }

        /// <summary>The Name of this Routing Rule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#name ApplicationGateway#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The routing rule priority, indicating the order in which rules are evaluated.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/application_gateway#priority ApplicationGateway#priority}
        /// </remarks>
        [JsiiProperty(name: "priority", typeJson: "{\"primitive\":\"number\"}")]
        public double Priority
        {
            get;
            set;
        }
    }
}
