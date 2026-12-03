using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateEndpoint
{
    [JsiiInterface(nativeType: typeof(IPrivateEndpointPrivateServiceConnection), fullyQualifiedName: "azurerm.privateEndpoint.PrivateEndpointPrivateServiceConnection")]
    public interface IPrivateEndpointPrivateServiceConnection
    {
        /// <summary>Whether the Private Endpoint requires manual approval from the remote resource owner.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#is_manual_connection PrivateEndpoint#is_manual_connection}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isManualConnection", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object IsManualConnection
        {
            get;
        }

        /// <summary>The Name of the Private Service Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Service Alias of the Private Link Enabled Remote Resource which this Private Endpoint should be connected to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_connection_resource_alias PrivateEndpoint#private_connection_resource_alias}
        /// </remarks>
        [JsiiProperty(name: "privateConnectionResourceAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PrivateConnectionResourceAlias
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the Private Link Enabled Remote Resource which this Private Endpoint should be connected to.</summary>
        /// <remarks>
        /// For a Web App or Function App slot, the parent Web App should be used in this field instead of a reference to the slot itself.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_connection_resource_id PrivateEndpoint#private_connection_resource_id}
        /// </remarks>
        [JsiiProperty(name: "privateConnectionResourceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PrivateConnectionResourceId
        {
            get
            {
                return null;
            }
        }

        /// <summary>A message passed to the owner of the remote resource when the Private Endpoint attempts to establish the connection to the remote resource.</summary>
        /// <remarks>
        /// The provider allows a maximum request message length of <c>140</c> characters, however the request message maximum length is dependent on the service the Private Endpoint is connected to. Only valid if <c>is_manual_connection</c> is set to <c>true</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#request_message PrivateEndpoint#request_message}
        /// </remarks>
        [JsiiProperty(name: "requestMessage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? RequestMessage
        {
            get
            {
                return null;
            }
        }

        /// <summary>A list of subresource names which the Private Endpoint can connect to. `subresource_names` corresponds to `group_id`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#subresource_names PrivateEndpoint#subresource_names}
        /// </remarks>
        [JsiiProperty(name: "subresourceNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? SubresourceNames
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IPrivateEndpointPrivateServiceConnection), fullyQualifiedName: "azurerm.privateEndpoint.PrivateEndpointPrivateServiceConnection")]
        internal sealed class _Proxy : DeputyBase, azurerm.PrivateEndpoint.IPrivateEndpointPrivateServiceConnection
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Whether the Private Endpoint requires manual approval from the remote resource owner.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#is_manual_connection PrivateEndpoint#is_manual_connection}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "isManualConnection", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object IsManualConnection
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>The Name of the Private Service Connection.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Service Alias of the Private Link Enabled Remote Resource which this Private Endpoint should be connected to.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_connection_resource_alias PrivateEndpoint#private_connection_resource_alias}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "privateConnectionResourceAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PrivateConnectionResourceAlias
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the Private Link Enabled Remote Resource which this Private Endpoint should be connected to.</summary>
            /// <remarks>
            /// For a Web App or Function App slot, the parent Web App should be used in this field instead of a reference to the slot itself.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_connection_resource_id PrivateEndpoint#private_connection_resource_id}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "privateConnectionResourceId", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PrivateConnectionResourceId
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A message passed to the owner of the remote resource when the Private Endpoint attempts to establish the connection to the remote resource.</summary>
            /// <remarks>
            /// The provider allows a maximum request message length of <c>140</c> characters, however the request message maximum length is dependent on the service the Private Endpoint is connected to. Only valid if <c>is_manual_connection</c> is set to <c>true</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#request_message PrivateEndpoint#request_message}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "requestMessage", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? RequestMessage
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A list of subresource names which the Private Endpoint can connect to. `subresource_names` corresponds to `group_id`.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#subresource_names PrivateEndpoint#subresource_names}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subresourceNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? SubresourceNames
            {
                get => GetInstanceProperty<string[]?>();
            }
        }
    }
}
