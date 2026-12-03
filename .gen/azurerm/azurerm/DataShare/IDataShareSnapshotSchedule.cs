using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataShare
{
    [JsiiInterface(nativeType: typeof(IDataShareSnapshotSchedule), fullyQualifiedName: "azurerm.dataShare.DataShareSnapshotSchedule")]
    public interface IDataShareSnapshotSchedule
    {
        /// <summary>The name of the snapshot schedule.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#name DataShare#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The interval of the synchronization with the source data.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#recurrence DataShare#recurrence}
        /// </remarks>
        [JsiiProperty(name: "recurrence", typeJson: "{\"primitive\":\"string\"}")]
        string Recurrence
        {
            get;
        }

        /// <summary>The synchronization with the source data's start time.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#start_time DataShare#start_time}
        /// </remarks>
        [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
        string StartTime
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDataShareSnapshotSchedule), fullyQualifiedName: "azurerm.dataShare.DataShareSnapshotSchedule")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataShare.IDataShareSnapshotSchedule
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the snapshot schedule.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#name DataShare#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The interval of the synchronization with the source data.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#recurrence DataShare#recurrence}
            /// </remarks>
            [JsiiProperty(name: "recurrence", typeJson: "{\"primitive\":\"string\"}")]
            public string Recurrence
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The synchronization with the source data's start time.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_share#start_time DataShare#start_time}
            /// </remarks>
            [JsiiProperty(name: "startTime", typeJson: "{\"primitive\":\"string\"}")]
            public string StartTime
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
