using Amazon.JSII.Runtime.Deputy;

#pragma warning disable CS0672,CS0809,CS1591

namespace cloudflare.SecurityTxt
{
    [JsiiInterface(nativeType: typeof(ISecurityTxtConfig), fullyQualifiedName: "cloudflare.securityTxt.SecurityTxtConfig")]
    public interface ISecurityTxtConfig : Io.Cdktn.ITerraformMetaArguments
    {
        /// <summary>Methods that researchers should use for reporting vulnerabilities.</summary>
        /// <remarks>
        /// Can be a URI for an email address, phone number, or URL.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#contact SecurityTxt#contact}
        /// </remarks>
        [JsiiProperty(name: "contact", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
        string[] Contact
        {
            get;
        }

        /// <summary>Whether or not to serve the security.txt file in this zone. If false, security.txt requests will pass through to the origin server.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#enabled SecurityTxt#enabled}
        /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
        /// </remarks>
        [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
        object Enabled
        {
            get;
        }

        /// <summary>RFC3339-formatted date and time string indicating the time that, after which, the contents of the security.txt file should be considered stale. It is recommended that this value is less than a year into the future.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#expires SecurityTxt#expires}
        /// </remarks>
        [JsiiProperty(name: "expires", typeJson: "{\"primitive\":\"string\"}")]
        string Expires
        {
            get;
        }

        /// <summary>Identifier.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#zone_id SecurityTxt#zone_id}
        /// </remarks>
        [JsiiProperty(name: "zoneId", typeJson: "{\"primitive\":\"string\"}")]
        string ZoneId
        {
            get;
        }

        /// <summary>Link(s) to a page where security researchers are recognised for their reports.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#acknowledgments SecurityTxt#acknowledgments}
        /// </remarks>
        [JsiiProperty(name: "acknowledgments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Acknowledgments
        {
            get
            {
                return null;
            }
        }

        /// <summary>Canonical URI where the security.txt file is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#canonical SecurityTxt#canonical}
        /// </remarks>
        [JsiiProperty(name: "canonical", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Canonical
        {
            get
            {
                return null;
            }
        }

        /// <summary>URI(s) pointing to a location where an encryption key that researchers should use for encrypted communications can be retrieved.</summary>
        /// <remarks>
        /// The key itself must not appear in this field.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#encryption SecurityTxt#encryption}
        /// </remarks>
        [JsiiProperty(name: "encryption", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Encryption
        {
            get
            {
                return null;
            }
        }

        /// <summary>Link(s) to any security-related job positions.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#hiring SecurityTxt#hiring}
        /// </remarks>
        [JsiiProperty(name: "hiring", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Hiring
        {
            get
            {
                return null;
            }
        }

        /// <summary>Link(s) to where a vulnerability disclosure policy is located.</summary>
        /// <remarks>
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#policy SecurityTxt#policy}
        /// </remarks>
        [JsiiProperty(name: "policy", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string[]? Policy
        {
            get
            {
                return null;
            }
        }

        /// <summary>Comma-separated list of natural languages that are preferred when submitting security reports.</summary>
        /// <remarks>
        /// Language codes should be as defined in RFC5646.
        ///
        /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#preferred_languages SecurityTxt#preferred_languages}
        /// </remarks>
        [JsiiProperty(name: "preferredLanguages", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
        [Amazon.JSII.Runtime.Deputy.JsiiOptional]
        string? PreferredLanguages
        {
            get
            {
                return null;
            }
        }

        [JsiiTypeProxy(nativeType: typeof(ISecurityTxtConfig), fullyQualifiedName: "cloudflare.securityTxt.SecurityTxtConfig")]
        internal sealed class _Proxy : DeputyBase, cloudflare.SecurityTxt.ISecurityTxtConfig
        {
            private _Proxy(ByRefValue reference): base(reference)
            {
            }

            /// <summary>Methods that researchers should use for reporting vulnerabilities.</summary>
            /// <remarks>
            /// Can be a URI for an email address, phone number, or URL.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#contact SecurityTxt#contact}
            /// </remarks>
            [JsiiProperty(name: "contact", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}")]
            public string[] Contact
            {
                get => GetInstanceProperty<string[]>()!;
            }

            /// <summary>Whether or not to serve the security.txt file in this zone. If false, security.txt requests will pass through to the origin server.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#enabled SecurityTxt#enabled}
            /// <para>Type union: either bool or <see cref="Io.Cdktn.IResolvable" /></para>
            /// </remarks>
            [JsiiProperty(name: "enabled", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"boolean\"},{\"fqn\":\"cdktn.IResolvable\"}]}}")]
            public object Enabled
            {
                get => GetInstanceProperty<object>()!;
            }

            /// <summary>RFC3339-formatted date and time string indicating the time that, after which, the contents of the security.txt file should be considered stale. It is recommended that this value is less than a year into the future.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#expires SecurityTxt#expires}
            /// </remarks>
            [JsiiProperty(name: "expires", typeJson: "{\"primitive\":\"string\"}")]
            public string Expires
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Identifier.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#zone_id SecurityTxt#zone_id}
            /// </remarks>
            [JsiiProperty(name: "zoneId", typeJson: "{\"primitive\":\"string\"}")]
            public string ZoneId
            {
                get => GetInstanceProperty<string>()!;
            }

            /// <summary>Link(s) to a page where security researchers are recognised for their reports.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#acknowledgments SecurityTxt#acknowledgments}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "acknowledgments", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Acknowledgments
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Canonical URI where the security.txt file is located.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#canonical SecurityTxt#canonical}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "canonical", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Canonical
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>URI(s) pointing to a location where an encryption key that researchers should use for encrypted communications can be retrieved.</summary>
            /// <remarks>
            /// The key itself must not appear in this field.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#encryption SecurityTxt#encryption}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "encryption", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Encryption
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Link(s) to any security-related job positions.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#hiring SecurityTxt#hiring}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "hiring", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Hiring
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Link(s) to where a vulnerability disclosure policy is located.</summary>
            /// <remarks>
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#policy SecurityTxt#policy}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "policy", typeJson: "{\"collection\":{\"elementtype\":{\"primitive\":\"string\"},\"kind\":\"array\"}}", isOptional: true)]
            public string[]? Policy
            {
                get => GetInstanceProperty<string[]?>();
            }

            /// <summary>Comma-separated list of natural languages that are preferred when submitting security reports.</summary>
            /// <remarks>
            /// Language codes should be as defined in RFC5646.
            ///
            /// Docs at Terraform Registry: {@link https://registry.terraform.io/providers/cloudflare/cloudflare/5.30.0/docs/resources/security_txt#preferred_languages SecurityTxt#preferred_languages}
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "preferredLanguages", typeJson: "{\"primitive\":\"string\"}", isOptional: true)]
            public string? PreferredLanguages
            {
                get => GetInstanceProperty<string?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either <see cref="Io.Cdktn.ISSHProvisionerConnection" /> or <see cref="Io.Cdktn.IWinrmProvisionerConnection" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "connection", typeJson: "{\"union\":{\"types\":[{\"fqn\":\"cdktn.SSHProvisionerConnection\"},{\"fqn\":\"cdktn.WinrmProvisionerConnection\"}]}}", isOptional: true)]
            public object? Connection
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: either double or <see cref="Io.Cdktn.TerraformCount" /></para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "count", typeJson: "{\"union\":{\"types\":[{\"primitive\":\"number\"},{\"fqn\":\"cdktn.TerraformCount\"}]}}", isOptional: true)]
            public object? Count
            {
                get => GetInstanceProperty<object?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "dependsOn", typeJson: "{\"collection\":{\"elementtype\":{\"fqn\":\"cdktn.ITerraformDependable\"},\"kind\":\"array\"}}", isOptional: true)]
            public Io.Cdktn.ITerraformDependable[]? DependsOn
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformDependable[]?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "forEach", typeJson: "{\"fqn\":\"cdktn.ITerraformIterator\"}", isOptional: true)]
            public Io.Cdktn.ITerraformIterator? ForEach
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformIterator?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "lifecycle", typeJson: "{\"fqn\":\"cdktn.TerraformResourceLifecycle\"}", isOptional: true)]
            public Io.Cdktn.ITerraformResourceLifecycle? Lifecycle
            {
                get => GetInstanceProperty<Io.Cdktn.ITerraformResourceLifecycle?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provider", typeJson: "{\"fqn\":\"cdktn.TerraformProvider\"}", isOptional: true)]
            public Io.Cdktn.TerraformProvider? Provider
            {
                get => GetInstanceProperty<Io.Cdktn.TerraformProvider?>();
            }

            /// <remarks>
            /// <strong>Stability</strong>: Experimental
            /// <para>Type union: (either <see cref="Io.Cdktn.IFileProvisioner" /> or <see cref="Io.Cdktn.ILocalExecProvisioner" /> or <see cref="Io.Cdktn.IRemoteExecProvisioner" />)[]</para>
            /// </remarks>
            [JsiiOptional]
            [JsiiProperty(name: "provisioners", typeJson: "{\"collection\":{\"elementtype\":{\"union\":{\"types\":[{\"fqn\":\"cdktn.FileProvisioner\"},{\"fqn\":\"cdktn.LocalExecProvisioner\"},{\"fqn\":\"cdktn.RemoteExecProvisioner\"}]}},\"kind\":\"array\"}}", isOptional: true)]
            public object[]? Provisioners
            {
                get => GetInstanceProperty<object[]?>();
            }
        }
    }
}
