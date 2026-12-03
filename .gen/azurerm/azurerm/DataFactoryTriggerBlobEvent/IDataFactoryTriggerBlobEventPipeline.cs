using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryTriggerBlobEvent
{
    [JsiiInterface(nativeType: typeof(IDataFactoryTriggerBlobEventPipeline), fullyQualifiedName: "azurerm.dataFactoryTriggerBlobEvent.DataFactoryTriggerBlobEventPipeline")]
    public interface IDataFactoryTriggerBlobEventPipeline
    {
        /// <summary>The Data Factory Pipeline name that the trigger will act on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_blob_event#name DataFactoryTriggerBlobEvent#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The Data Factory Pipeline parameters that the trigger will act on.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_blob_event#parameters DataFactoryTriggerBlobEvent#parameters}
        /// </remarks>
        [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        System.Collections.Generic.IDictionary<string, string>? Parameters
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataFactoryTriggerBlobEventPipeline), fullyQualifiedName: "azurerm.dataFactoryTriggerBlobEvent.DataFactoryTriggerBlobEventPipeline")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataFactoryTriggerBlobEvent.IDataFactoryTriggerBlobEventPipeline
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The Data Factory Pipeline name that the trigger will act on.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_blob_event#name DataFactoryTriggerBlobEvent#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The Data Factory Pipeline parameters that the trigger will act on.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_trigger_blob_event#parameters DataFactoryTriggerBlobEvent#parameters}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "parameters", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"map\"}}", isOptional: true)]
            public System.Collections.Generic.IDictionary<string, string>? Parameters
            {
                get => GetInstanceProperty<System.Collections.Generic.IDictionary<string, string>?>();
            }
        }
    }
}
