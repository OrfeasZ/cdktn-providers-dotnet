using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.PrivateEndpoint
{
    #pragma warning disable CS8618

    [JsiiByValue(fqn: "azurerm.privateEndpoint.PrivateEndpointPrivateServiceConnection")]
    public class PrivateEndpointPrivateServiceConnection : azurerm.PrivateEndpoint.IPrivateEndpointPrivateServiceConnection
    {
        private object _isManualConnection;

        /// <summary>Whether the Private Endpoint requires manual approval from the remote resource owner.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#is_manual_connection PrivateEndpoint#is_manual_connection}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "isManualConnection", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        public object IsManualConnection
        {
            get => _isManualConnection;
            set
            {
                if (Amazon.JSII.Runtime.Configuration.RuntimeTypeChecking)
                {
                    switch (value)
                    {
                        case bool cast_cd4240:
                            break;
                        case Io.Cdktn.IResolvable cast_cd4240:
                            break;
                        case Amazon.JSII.Runtime.Deputy.AnonymousObject cast_cd4240:
                            // Not enough information to type-check...
                            break;
                        case null:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received null", nameof(value));
                        default:
                            throw new System.ArgumentException($"Expected {nameof(value)} to be one of: bool, {typeof(Io.Cdktn.IResolvable).FullName}; received {value.GetType().FullName}", nameof(value));
                    }
                }
                _isManualConnection = value;
            }
        }

        /// <summary>The Name of the Private Service Connection.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#name PrivateEndpoint#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        public string Name
        {
            get;
            set;
        }

        /// <summary>The Service Alias of the Private Link Enabled Remote Resource which this Private Endpoint should be connected to.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#private_connection_resource_alias PrivateEndpoint#private_connection_resource_alias}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "privateConnectionResourceAlias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? PrivateConnectionResourceAlias
        {
            get;
            set;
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
            get;
            set;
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
            get;
            set;
        }

        /// <summary>A list of subresource names which the Private Endpoint can connect to. `subresource_names` corresponds to `group_id`.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/private_endpoint#subresource_names PrivateEndpoint#subresource_names}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subresourceNames", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        public string[]? SubresourceNames
        {
            get;
            set;
        }
    }
}
