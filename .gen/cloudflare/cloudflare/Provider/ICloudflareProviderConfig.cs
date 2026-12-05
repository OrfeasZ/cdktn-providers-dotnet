using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.Provider
{
    [JsiiInterface(nativeType: typeof(ICloudflareProviderConfig), fullyQualifiedName: "cloudflare.provider.CloudflareProviderConfig")]
    public interface ICloudflareProviderConfig
    {
        /// <summary>Alias name.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#alias CloudflareProvider#alias}
        /// </remarks>
        [JsiiProperty(name: "alias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Alias
        {
            get
            {
                return null;
            }
        }

        /// <summary>The API key for operations.</summary>
        /// <remarks>
        /// Alternatively, can be configured using the <c>CLOUDFLARE_API_KEY</c> environment variable. API keys are <a href="https://developers.cloudflare.com/fundamentals/api/get-started/keys/#limitations">now considered legacy by Cloudflare</a>, API tokens should be used instead. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_key CloudflareProvider#api_key}
        /// </remarks>
        [JsiiProperty(name: "apiKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ApiKey
        {
            get
            {
                return null;
            }
        }

        /// <summary>The API Token for operations.</summary>
        /// <remarks>
        /// Alternatively, can be configured using the <c>CLOUDFLARE_API_TOKEN</c> environment variable. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_token CloudflareProvider#api_token}
        /// </remarks>
        [JsiiProperty(name: "apiToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ApiToken
        {
            get
            {
                return null;
            }
        }

        /// <summary>A special Cloudflare API key good for a restricted set of endpoints.</summary>
        /// <remarks>
        /// Alternatively, can be configured using the <c>CLOUDFLARE_API_USER_SERVICE_KEY</c> environment variable. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_user_service_key CloudflareProvider#api_user_service_key}
        /// </remarks>
        [JsiiProperty(name: "apiUserServiceKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? ApiUserServiceKey
        {
            get
            {
                return null;
            }
        }

        /// <summary>Value to override the default HTTP client base URL. Alternatively, can be configured using the `base_url` environment variable.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#base_url CloudflareProvider#base_url}
        /// </remarks>
        [JsiiProperty(name: "baseUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? BaseUrl
        {
            get
            {
                return null;
            }
        }

        /// <summary>A registered Cloudflare email address.</summary>
        /// <remarks>
        /// Alternatively, can be configured using the <c>CLOUDFLARE_EMAIL</c> environment variable. Required when using <c>api_key</c>. Conflicts with <c>api_token</c>.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#email CloudflareProvider#email}
        /// </remarks>
        [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? Email
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum retry delay in whole seconds.</summary>
        /// <remarks>
        /// Defaults to 30. Must be at least min_backoff. A <c>Retry-After</c> or <c>Retry-After-Ms</c> header from the API takes precedence and is not capped. Alternatively, can be configured using the <c>CLOUDFLARE_V5_MAX_BACKOFF</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#max_backoff CloudflareProvider#max_backoff}
        /// </remarks>
        [JsiiProperty(name: "maxBackoff", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MaxBackoff
        {
            get
            {
                return null;
            }
        }

        /// <summary>Initial retry delay in whole seconds.</summary>
        /// <remarks>
        /// Defaults to 1. The delay doubles on each retry up to max_backoff, less up to a quarter of it as jitter. A <c>Retry-After</c> or <c>Retry-After-Ms</c> header from the API takes precedence. Set both min_backoff and max_backoff to 0 for immediate retries. Alternatively, can be configured using the <c>CLOUDFLARE_V5_MIN_BACKOFF</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#min_backoff CloudflareProvider#min_backoff}
        /// </remarks>
        [JsiiProperty(name: "minBackoff", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? MinBackoff
        {
            get
            {
                return null;
            }
        }

        /// <summary>Maximum retries after the initial attempt (0 through 35) for connection errors and 408, 409, 429 and 5xx responses.</summary>
        /// <remarks>
        /// Defaults to 4. Set to 0 to turn retries off. The upper bound prevents duration overflow in the current SDK's connection-error backoff. Alternatively, can be configured using the <c>CLOUDFLARE_V5_RETRIES</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#retries CloudflareProvider#retries}
        /// </remarks>
        [JsiiProperty(name: "retries", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Retries
        {
            get
            {
                return null;
            }
        }

        /// <summary>Requests per second, shared by every resource, data source and retry in this provider instance, with a burst of one.</summary>
        /// <remarks>
        /// Defaults to 4, which matches the API limit of 1200 requests per 5 minutes per user. Set to 0 to turn pacing off. Alternatively, can be configured using the <c>CLOUDFLARE_V5_RPS</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#rps CloudflareProvider#rps}
        /// </remarks>
        [JsiiProperty(name: "rps", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        double? Rps
        {
            get
            {
                return null;
            }
        }

        /// <summary>A value to append to the HTTP User Agent for all API calls.</summary>
        /// <remarks>
        /// This value is not something most users need to modify however, if you are using a non-standard provider or operator configuration, this is recommended to assist in uniquely identifying your traffic. <strong>Setting this value will remove the Terraform version from the HTTP User Agent string and may have unintended consequences</strong>. Alternatively, can be configured using the <c>CLOUDFLARE_USER_AGENT_OPERATOR_SUFFIX</c> environment variable.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#user_agent_operator_suffix CloudflareProvider#user_agent_operator_suffix}
        /// </remarks>
        [JsiiProperty(name: "userAgentOperatorSuffix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? UserAgentOperatorSuffix
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ICloudflareProviderConfig), fullyQualifiedName: "cloudflare.provider.CloudflareProviderConfig")]
        internal sealed class _Proxy : DeputyBase, cloudflare.Provider.ICloudflareProviderConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Alias name.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#alias CloudflareProvider#alias}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "alias", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Alias
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The API key for operations.</summary>
            /// <remarks>
            /// Alternatively, can be configured using the <c>CLOUDFLARE_API_KEY</c> environment variable. API keys are <a href="https://developers.cloudflare.com/fundamentals/api/get-started/keys/#limitations">now considered legacy by Cloudflare</a>, API tokens should be used instead. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_key CloudflareProvider#api_key}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "apiKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ApiKey
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>The API Token for operations.</summary>
            /// <remarks>
            /// Alternatively, can be configured using the <c>CLOUDFLARE_API_TOKEN</c> environment variable. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_token CloudflareProvider#api_token}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "apiToken", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ApiToken
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A special Cloudflare API key good for a restricted set of endpoints.</summary>
            /// <remarks>
            /// Alternatively, can be configured using the <c>CLOUDFLARE_API_USER_SERVICE_KEY</c> environment variable. Must provide only one of <c>api_key</c>, <c>api_token</c>, <c>api_user_service_key</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#api_user_service_key CloudflareProvider#api_user_service_key}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "apiUserServiceKey", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? ApiUserServiceKey
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Value to override the default HTTP client base URL. Alternatively, can be configured using the `base_url` environment variable.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#base_url CloudflareProvider#base_url}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "baseUrl", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? BaseUrl
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>A registered Cloudflare email address.</summary>
            /// <remarks>
            /// Alternatively, can be configured using the <c>CLOUDFLARE_EMAIL</c> environment variable. Required when using <c>api_key</c>. Conflicts with <c>api_token</c>.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#email CloudflareProvider#email}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "email", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? Email
            {
                get => GetInstanceProperty<string?>();
            }

            /// <summary>Maximum retry delay in whole seconds.</summary>
            /// <remarks>
            /// Defaults to 30. Must be at least min_backoff. A <c>Retry-After</c> or <c>Retry-After-Ms</c> header from the API takes precedence and is not capped. Alternatively, can be configured using the <c>CLOUDFLARE_V5_MAX_BACKOFF</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#max_backoff CloudflareProvider#max_backoff}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "maxBackoff", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MaxBackoff
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Initial retry delay in whole seconds.</summary>
            /// <remarks>
            /// Defaults to 1. The delay doubles on each retry up to max_backoff, less up to a quarter of it as jitter. A <c>Retry-After</c> or <c>Retry-After-Ms</c> header from the API takes precedence. Set both min_backoff and max_backoff to 0 for immediate retries. Alternatively, can be configured using the <c>CLOUDFLARE_V5_MIN_BACKOFF</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#min_backoff CloudflareProvider#min_backoff}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "minBackoff", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? MinBackoff
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Maximum retries after the initial attempt (0 through 35) for connection errors and 408, 409, 429 and 5xx responses.</summary>
            /// <remarks>
            /// Defaults to 4. Set to 0 to turn retries off. The upper bound prevents duration overflow in the current SDK's connection-error backoff. Alternatively, can be configured using the <c>CLOUDFLARE_V5_RETRIES</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#retries CloudflareProvider#retries}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "retries", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Retries
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>Requests per second, shared by every resource, data source and retry in this provider instance, with a burst of one.</summary>
            /// <remarks>
            /// Defaults to 4, which matches the API limit of 1200 requests per 5 minutes per user. Set to 0 to turn pacing off. Alternatively, can be configured using the <c>CLOUDFLARE_V5_RPS</c> environment variable. Explicit configuration takes precedence. Legacy v4 request-policy environment variables are ignored.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#rps CloudflareProvider#rps}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "rps", typeJson: "{\"primitive\":\"number\"}", isOptional: true)]
            public double? Rps
            {
                get => GetInstanceProperty<double?>();
            }

            /// <summary>A value to append to the HTTP User Agent for all API calls.</summary>
            /// <remarks>
            /// This value is not something most users need to modify however, if you are using a non-standard provider or operator configuration, this is recommended to assist in uniquely identifying your traffic. <strong>Setting this value will remove the Terraform version from the HTTP User Agent string and may have unintended consequences</strong>. Alternatively, can be configured using the <c>CLOUDFLARE_USER_AGENT_OPERATOR_SUFFIX</c> environment variable.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs#user_agent_operator_suffix CloudflareProvider#user_agent_operator_suffix}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "userAgentOperatorSuffix", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? UserAgentOperatorSuffix
            {
                get => GetInstanceProperty<string?>();
            }
        }
    }
}
