using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.StorageAccountTableProperties
{
    [JsiiInterface(nativeType: typeof(IStorageAccountTablePropertiesMinuteMetrics), fullyQualifiedName: "azurerm.storageAccountTableProperties.StorageAccountTablePropertiesMinuteMetrics")]
    public interface IStorageAccountTablePropertiesMinuteMetrics
    {
        /// <summary>The version of storage analytics to configure.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#version StorageAccountTableProperties#version}
        /// </remarks>
        [JsiiProperty(name: "version", typeJson: "{\"primitive\":\"string\"}")]
        string Version
        {
            get;
        }

        /// <summary>Whether metrics should generate summary statistics for called API operations.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#include_apis StorageAccountTableProperties#include_apis}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "includeApis", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        object? IncludeApis
        {
            get
            {
                return null;
            }
        }

        /// <summary>The number of days that logs will be retained.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#retention_policy_days StorageAccountTableProperties#retention_policy_days}
        /// </remarks>
        [JsiiProperty(name: "retentionPolicyDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? RetentionPolicyDays
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(IStorageAccountTablePropertiesMinuteMetrics), fullyQualifiedName: "azurerm.storageAccountTableProperties.StorageAccountTablePropertiesMinuteMetrics")]
        internal sealed class _Proxy : DeputyBase, azurerm.StorageAccountTableProperties.IStorageAccountTablePropertiesMinuteMetrics
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>The version of storage analytics to configure.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#version StorageAccountTableProperties#version}
            /// </remarks>
            [JsiiProperty(name: "version", typeJson: "{\"primitive\":\"string\"}")]
            public string Version
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Whether metrics should generate summary statistics for called API operations.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#include_apis StorageAccountTableProperties#include_apis}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "includeApis", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}", isOptional: true)]
            public object? IncludeApis
            {
                get => GetInstanceProperty<object?>();
            }

            /// <summary>The number of days that logs will be retained.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/storage_account_table_properties#retention_policy_days StorageAccountTableProperties#retention_policy_days}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "retentionPolicyDays", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? RetentionPolicyDays
            {
                get => GetInstanceProperty<double?>();
            }
        }
    }
}
