using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.EventgridDomain
{
    [JsiiInterface(nativeType: typeof(IEventgridDomainInputMappingFields), fullyQualifiedName: "azurerm.eventgridDomain.EventgridDomainInputMappingFields")]
    public interface IEventgridDomainInputMappingFields
    {
        /// <summary>The data version of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#data_version EventgridDomain#data_version}
        /// </remarks>
        [JsiiProperty(name: "dataVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? DataVersion
        {
            get
            {
                return null;
            }
        }

        /// <summary>The event time of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#event_time EventgridDomain#event_time}
        /// </remarks>
        [JsiiProperty(name: "eventTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EventTime
        {
            get
            {
                return null;
            }
        }

        /// <summary>The event type of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#event_type EventgridDomain#event_type}
        /// </remarks>
        [JsiiProperty(name: "eventType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? EventType
        {
            get
            {
                return null;
            }
        }

        /// <summary>The ID of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#id EventgridDomain#id}
        ///
        /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
        /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
        /// </remarks>
        [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Id
        {
            get
            {
                return null;
            }
        }

        /// <summary>The subject of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#subject EventgridDomain#subject}
        /// </remarks>
        [JsiiProperty(name: "subject", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Subject
        {
            get
            {
                return null;
            }
        }

        /// <summary>The topic of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#topic EventgridDomain#topic}
        /// </remarks>
        [JsiiProperty(name: "topic", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Topic
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IEventgridDomainInputMappingFields), fullyQualifiedName: "azurerm.eventgridDomain.EventgridDomainInputMappingFields")]
        internal sealed class _Proxy : DeputyBase, azurerm.EventgridDomain.IEventgridDomainInputMappingFields
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The data version of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#data_version EventgridDomain#data_version}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dataVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? DataVersion
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The event time of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#event_time EventgridDomain#event_time}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "eventTime", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EventTime
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The event type of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#event_type EventgridDomain#event_type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "eventType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? EventType
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The ID of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#id EventgridDomain#id}
            ///
            /// Please be aware that the id field is automatically added to all resources in Terraform providers using a Terraform provider SDK version below 2.
            /// If you experience problems setting this value it might not be settable. Please take a look at the provider documentation to ensure it should be settable.
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "id", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Id
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The subject of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#subject EventgridDomain#subject}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "subject", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Subject
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The topic of the EventGrid Event to associate with the domain.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_domain#topic EventgridDomain#topic}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "topic", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Topic
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
