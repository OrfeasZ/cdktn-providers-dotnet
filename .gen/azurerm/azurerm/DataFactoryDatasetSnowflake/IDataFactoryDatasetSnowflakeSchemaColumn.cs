using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.DataFactoryDatasetSnowflake
{
    [JsiiInterface(nativeType: typeof(IDataFactoryDatasetSnowflakeSchemaColumn), fullyQualifiedName: "azurerm.dataFactoryDatasetSnowflake.DataFactoryDatasetSnowflakeSchemaColumn")]
    public interface IDataFactoryDatasetSnowflakeSchemaColumn
    {
        /// <summary>The name of the column.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#name DataFactoryDatasetSnowflake#name}
        /// </remarks>
        [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
        string Name
        {
            get;
        }

        /// <summary>The total number of digits allowed.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#precision DataFactoryDatasetSnowflake#precision}
        /// </remarks>
        [JsiiProperty(name: "precision", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Precision
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of digits allowed to the right of the decimal point.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#scale DataFactoryDatasetSnowflake#scale}
        /// </remarks>
        [JsiiProperty(name: "scale", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Scale
        {
            get
            {
                return null;
            }
        }

        /// <summary>Type of the column. These values are case sensitive.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#type DataFactoryDatasetSnowflake#type}
        /// </remarks>
        [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Type
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IDataFactoryDatasetSnowflakeSchemaColumn), fullyQualifiedName: "azurerm.dataFactoryDatasetSnowflake.DataFactoryDatasetSnowflakeSchemaColumn")]
        internal sealed class _Proxy : DeputyBase, azurerm.DataFactoryDatasetSnowflake.IDataFactoryDatasetSnowflakeSchemaColumn
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The name of the column.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#name DataFactoryDatasetSnowflake#name}
            /// </remarks>
            [JsiiProperty(name: "name", typeJson: "{\"primitive\":\"string\"}")]
            public string Name
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>The total number of digits allowed.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#precision DataFactoryDatasetSnowflake#precision}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "precision", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Precision
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>The number of digits allowed to the right of the decimal point.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#scale DataFactoryDatasetSnowflake#scale}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "scale", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Scale
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Type of the column. These values are case sensitive.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/data_factory_dataset_snowflake#type DataFactoryDatasetSnowflake#type}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "type", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Type
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
