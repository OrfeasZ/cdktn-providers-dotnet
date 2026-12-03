using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace azurerm.SignalrService
{
    [JsiiInterface(nativeType: typeof(ISignalrServiceCors), fullyQualifiedName: "azurerm.signalrService.SignalrServiceCors")]
    public interface ISignalrServiceCors
    {
        /// <summary>A list of origins which should be able to make cross-origin calls.</summary>
        /// <remarks>
        /// <c>*</c> can be used to allow all calls.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#allowed_origins SignalrService#allowed_origins}
        /// </remarks>
        [JsiiProperty(name: "allowedOrigins", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] AllowedOrigins
        {
            get;
        }

        [JsiiTypeProxy(nativeType: typeof(ISignalrServiceCors), fullyQualifiedName: "azurerm.signalrService.SignalrServiceCors")]
        internal sealed class _Proxy : DeputyBase, azurerm.SignalrService.ISignalrServiceCors
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>A list of origins which should be able to make cross-origin calls.</summary>
            /// <remarks>
            /// <c>*</c> can be used to allow all calls.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/hashicorp/azurerm/5.16.0/docs/resources/signalr_service#allowed_origins SignalrService#allowed_origins}
            /// </remarks>
            [JsiiProperty(name: "allowedOrigins", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] AllowedOrigins
            {
                get => GetInstanceProperty<string[]>()!;
            }
        }
    }
}
