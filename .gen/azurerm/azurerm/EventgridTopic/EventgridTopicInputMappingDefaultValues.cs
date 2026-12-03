using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.EventgridTopic
{
    [JsiiByValue(fqn: "azurerm.eventgridTopic.EventgridTopicInputMappingDefaultValues")]
    public class EventgridTopicInputMappingDefaultValues : azurerm.EventgridTopic.IEventgridTopicInputMappingDefaultValues
    {
        /// <summary>The default data version of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_topic#data_version EventgridTopic#data_version}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "dataVersion", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? DataVersion
        {
            get;
            set;
        }

        /// <summary>The default event type of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_topic#event_type EventgridTopic#event_type}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "eventType", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? EventType
        {
            get;
            set;
        }

        /// <summary>The default subject of the EventGrid Event to associate with the domain.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/eventgrid_topic#subject EventgridTopic#subject}
        /// </remarks>
        [JsiiOptional]
        [JsiiProperty(name: "subject", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        public string? Subject
        {
            get;
            set;
        }
    }
}
