using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace oci.DataSafeReportDefinition
{
    [JsiiInterface(nativeType: typeof(IDataSafeReportDefinitionAttestations), fullyQualifiedName: "oci.dataSafeReportDefinition.DataSafeReportDefinitionAttestations")]
    public interface IDataSafeReportDefinitionAttestations
    {
        /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/data_safe_report_definition#text DataSafeReportDefinition#text}.</summary>
        [JsiiProperty(name: "text", typeJson: "{\"primitive\":\"string\"}")]
        string Text
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(IDataSafeReportDefinitionAttestations), fullyQualifiedName: "oci.dataSafeReportDefinition.DataSafeReportDefinitionAttestations")]
        internal sealed class _Proxy : DeputyBase, oci.DataSafeReportDefinition.IDataSafeReportDefinitionAttestations
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Docs at Terraform Registry: {@link https://registry.terraform.io/providers/oracle/oci/9.16.0/docs/resources/data_safe_report_definition#text DataSafeReportDefinition#text}.</summary>
            [JsiiProperty(name: "text", typeJson: "{\"primitive\":\"string\"}")]
            public string Text
            {
                get => GetInstanceProperty<string>()!;
            }
        }
    }
}
