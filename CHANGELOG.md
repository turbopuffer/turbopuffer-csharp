# Changelog

## [0.16.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.15.0...v0.16.0) (2026-12-21)


### Features

* docs: add an error responses page ([6334c87](https://github.com/turbopuffer/turbopuffer-csharp/commit/6334c87ec7ea9b3cf1b9555fb0464a011026ed42))
* spec: add order_by as an alias of rank_by ([ba55fcc](https://github.com/turbopuffer/turbopuffer-csharp/commit/ba55fccc1a5180b4773f8e7eb08d9dff824f6f5f))
* support aggregate expressions and all aggregate functions ([#69](https://github.com/turbopuffer/turbopuffer-csharp/issues/69)) ([0b5d753](https://github.com/turbopuffer/turbopuffer-csharp/commit/0b5d753b279f136aa0ef91d783619b5cf5f719d0))
* tpuf-engine: report percentage progress in `copy_from_namespace` ([7eb1fd7](https://github.com/turbopuffer/turbopuffer-csharp/commit/7eb1fd7a4bbe7fbbfd6f91cc809649762cfe4d0f))
* type `OrderBy` as `RankBy` ([#70](https://github.com/turbopuffer/turbopuffer-csharp/issues/70)) ([3aa726f](https://github.com/turbopuffer/turbopuffer-csharp/commit/3aa726f1632e04e25434e64fb4bc656fb2b005a6))


### Chores

* restore CRLF line endings in query params models ([c1ce6ca](https://github.com/turbopuffer/turbopuffer-csharp/commit/c1ce6caaff370686f5ad603a888acd63451f2647))

## [0.15.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.14.0...v0.15.0) (2026-12-15)


### Features

* add base64 vector helpers to rows ([#65](https://github.com/turbopuffer/turbopuffer-csharp/issues/65)) ([6984597](https://github.com/turbopuffer/turbopuffer-csharp/commit/6984597752ffa8700141dec4d77c94db514ba077))
* Send client-generated request IDs ([#55](https://github.com/turbopuffer/turbopuffer-csharp/issues/55)) ([1996b72](https://github.com/turbopuffer/turbopuffer-csharp/commit/1996b72c2616102f2830896ca772975d000353de))
* spec: fill in and fix OpenAPI descriptions, and lint for missing ones ([45f11a4](https://github.com/turbopuffer/turbopuffer-csharp/commit/45f11a441401845d6487031cd96f30d1614ecded))


### Performance Improvements

* gzip request bodies at the fastest compression level ([#66](https://github.com/turbopuffer/turbopuffer-csharp/issues/66)) ([10f384f](https://github.com/turbopuffer/turbopuffer-csharp/commit/10f384f5fcf8cbde9594da5137460a8482f615d3))
* send JSON bodies as UTF-8 bytes without escaping '+' or HTML characters ([c0e270e](https://github.com/turbopuffer/turbopuffer-csharp/commit/c0e270e4df99f23282053d4fdd17bde1e77c4d52))


### Styles

* restore CRLF line endings in the copy and branch params ([#67](https://github.com/turbopuffer/turbopuffer-csharp/issues/67)) ([bf9d916](https://github.com/turbopuffer/turbopuffer-csharp/commit/bf9d916d0db65785c6362f8af3c3496cf050761e))

## [0.14.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.13.0...v0.14.0) (2026-12-14)


### Features

* spec: add last_write_at, defaults, and the delete 404 ([34598c4](https://github.com/turbopuffer/turbopuffer-csharp/commit/34598c40fc055a049a070e6f9b283a122943e2ee))

## [0.13.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.12.0...v0.13.0) (2026-12-10)


### Features

* openapi: add encryption_context to customer-managed encryption ([f837016](https://github.com/turbopuffer/turbopuffer-csharp/commit/f8370164c43fac4ed4282a98f180d5a64786070e))
* spec: split query consistency into strong and eventual variants ([14c67a3](https://github.com/turbopuffer/turbopuffer-csharp/commit/14c67a3dc5104a21103e53cf67ef3760ae85752b))
* tpuf-engine: add max_staleness_seconds to eventual consistency ([76d3e41](https://github.com/turbopuffer/turbopuffer-csharp/commit/76d3e410d0a91a00073a6206552ecee5f174b64a))


### Bug Fixes

* retry requests that hit the client's timeout ([#60](https://github.com/turbopuffer/turbopuffer-csharp/issues/60)) ([7307a21](https://github.com/turbopuffer/turbopuffer-csharp/commit/7307a21c8cc54c31ae75078bbda19a73be682dde))


### Chores

* keep custom code out of spec-driven generated files ([#58](https://github.com/turbopuffer/turbopuffer-csharp/issues/58)) ([32f2b19](https://github.com/turbopuffer/turbopuffer-csharp/commit/32f2b192d5c9e3c32945bde859f506574a0571cd))

## [0.12.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.11.0...v0.12.0) (2026-10-20)


### Features

* Listen via request observer and send client telemetry ([8a3f0ff](https://github.com/turbopuffer/turbopuffer-csharp/commit/8a3f0ff336882236f66cd44eb580723a6dac9ee8))
* OpenAPI: Add missing descriptions to prettify docblocks in output SDKs ([748a5e9](https://github.com/turbopuffer/turbopuffer-csharp/commit/748a5e927fba4c542f27202fd06bde5d24414618))
* OpenAPI: More unsigned ints for Rust to make `u64` ([22b38eb](https://github.com/turbopuffer/turbopuffer-csharp/commit/22b38eb6ce193f5d33ac592538b309d88c6da721))

## [0.11.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.10.0...v0.11.0) (2026-10-13)


### Features

* rerank: support reranking with a model ([f91fc8f](https://github.com/turbopuffer/turbopuffer-csharp/commit/f91fc8f10b1a94930d581110e939ef64b2e09fd3))

## [0.10.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.9.0...v0.10.0) (2026-10-08)


### Features

* embedding: openapi embedding stats ([7f56fd7](https://github.com/turbopuffer/turbopuffer-csharp/commit/7f56fd778dfdd6d9cb39b20844609317dc809f3f))
* metadata: expose unindexed_rows in index status ([08988b9](https://github.com/turbopuffer/turbopuffer-csharp/commit/08988b9d58b81bbe3583b00edf299c21a8069344))

## [0.9.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.8.0...v0.9.0) (2026-10-07)


### Features

* stainless to stlc migration ([fd5b85a](https://github.com/turbopuffer/turbopuffer-csharp/commit/fd5b85af186c2cee7074e072f622c43dbacfdf2f))
* stlc: qol fixes ([21174ba](https://github.com/turbopuffer/turbopuffer-csharp/commit/21174ba5ce6facf084bfdd41ffc3521b7c561fae))

## 0.8.0 (2026-09-18)

Full Changelog: [v0.7.0...v0.8.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.7.0...v0.8.0)

### Features

* Add `read_only` namespace field ([535b36b](https://github.com/turbopuffer/turbopuffer-csharp/commit/535b36b1a390a39355efb9b98f269ca3773035d9))
* **api:** Merge remote-tracking branch 'origin/preview/benesch/named-rerank-limit-schema' ([d2cc2b9](https://github.com/turbopuffer/turbopuffer-csharp/commit/d2cc2b9dd5c8066973fb848c49958123a2a2c221))
* Apply limit on rerank_by when provided ([a4fb11d](https://github.com/turbopuffer/turbopuffer-csharp/commit/a4fb11d2cb0f37026bbae91332ea9b1eb6baddda))
* engine,openapi: async copy_from_namespace endpoints ([c191894](https://github.com/turbopuffer/turbopuffer-csharp/commit/c191894cbc41ac85c544e75babae14fde1ecec4f))
* spec: no-op change to Stainless spec ([418b76a](https://github.com/turbopuffer/turbopuffer-csharp/commit/418b76ab3f6071840653f25ef8bc0d0033fd6f5f))
* tpuf-engine: Adding pagination through `offset` ([9750dbe](https://github.com/turbopuffer/turbopuffer-csharp/commit/9750dbef15900c838d8c884390157c71df8d6436))
* tpuf-engine: expose billed_replicas in pinning metadata ([412be87](https://github.com/turbopuffer/turbopuffer-csharp/commit/412be87d19e92abbe225ee4b068ec54b471947f4))


### Bug Fixes

* correct namespace tests and async copy requests ([#47](https://github.com/turbopuffer/turbopuffer-csharp/issues/47)) ([46c1ab9](https://github.com/turbopuffer/turbopuffer-csharp/commit/46c1ab9687d94dda2f9e26791e7cc733436822ff))

## 0.7.0 (2026-07-30)

Full Changelog: [v0.6.0...v0.7.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.6.0...v0.7.0)

### Features

* openapi: add RRF `weights` parameter ([0650240](https://github.com/turbopuffer/turbopuffer-csharp/commit/065024073abc6d63adc28e7770ddfbba28690d8e))
* spec: expose computed attributes ([4b5252b](https://github.com/turbopuffer/turbopuffer-csharp/commit/4b5252b0a57ccfd7a0fd5c168fc8fb1850e54677))
* spec: hide HighlightConfig.rank_fragments_by's RankBy ref from Stainless ([382bc6b](https://github.com/turbopuffer/turbopuffer-csharp/commit/382bc6be4c9830dc747cca8e63e47e8dcb9c3b16))
* spec: make compute_attributes value x-stainless-any ([fb5e36d](https://github.com/turbopuffer/turbopuffer-csharp/commit/fb5e36d16c6791bae4158419428e0c4ba3cd8bd0))
* spec: rename HighlightConfig -&gt; HighlightConfigParams ([aac0a41](https://github.com/turbopuffer/turbopuffer-csharp/commit/aac0a413ea019cae295ad347ec6d8ca9c8955378))
* **stlc:** configurable CI runner and private-production-repo support in workflow templates ([3dfbd1b](https://github.com/turbopuffer/turbopuffer-csharp/commit/3dfbd1b4406067521942d1e6748b96fd0930fa96))
* type compute_attributes as the Expr union (turbopuffer[#10694](https://github.com/turbopuffer/turbopuffer-csharp/issues/10694)) ([#45](https://github.com/turbopuffer/turbopuffer-csharp/issues/45)) ([4cdc504](https://github.com/turbopuffer/turbopuffer-csharp/commit/4cdc504a3e5fad126de77fff195ace9fe1ccb752))


### Bug Fixes

* **client:** tolerate JSON null in required untyped fields and prefer more specific union variants ([a019f05](https://github.com/turbopuffer/turbopuffer-csharp/commit/a019f052b3c85dc626cdbff3f0c92477c5251930))


### Chores

* regenerate custom types for compute attributes ([#42](https://github.com/turbopuffer/turbopuffer-csharp/issues/42)) ([5f082d4](https://github.com/turbopuffer/turbopuffer-csharp/commit/5f082d4ced556446a1c8f55dd83f7532e1432b7f))

## 0.6.0 (2026-07-03)

Full Changelog: [v0.5.0...v0.6.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.5.0...v0.6.0)

### Features

* spec: add sharding config to the openapi spec ([3c2fd20](https://github.com/turbopuffer/turbopuffer-csharp/commit/3c2fd2027e901735e472264e1b35cc3230a7eb17))
* support late_interaction parameter in sdks ([fc7667c](https://github.com/turbopuffer/turbopuffer-csharp/commit/fc7667c3699708383c75539377d01893dacab6f7))


### Chores

* regenerate custom types ([6fce094](https://github.com/turbopuffer/turbopuffer-csharp/commit/6fce094ed9bc509f245d82e7a797b5455cadd97d))


### Documentation

* rename /docs/overview to /docs/api-overview ([889a165](https://github.com/turbopuffer/turbopuffer-csharp/commit/889a16563da50911e4b8aba02ffa2760961542d5))

## 0.5.0 (2026-06-17)

Full Changelog: [v0.4.0...v0.5.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.4.0...v0.5.0)

### Features

* transparent async polling ([#38](https://github.com/turbopuffer/turbopuffer-csharp/issues/38)) ([5937488](https://github.com/turbopuffer/turbopuffer-csharp/commit/5937488043e8c215b7247722b663e5dc3927ea8d))

## 0.4.0 (2026-06-09)

Full Changelog: [v0.3.0...v0.4.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.3.0...v0.4.0)

### Features

* tpuf-engine: support dest_encryption in copy_from_namespace ([589e537](https://github.com/turbopuffer/turbopuffer-csharp/commit/589e537f43af49085bf4427684f0cff7d421dc4f))

## 0.3.0 (2026-06-08)

Full Changelog: [v0.2.0...v0.3.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.2.0...v0.3.0)

### Features

* stainless: update sdks to support case-insensitive fuzzy filter ([410c8da](https://github.com/turbopuffer/turbopuffer-csharp/commit/410c8da9e17a55d835117429603cfaefcd0d1844))

## 0.2.0 (2026-06-03)

Full Changelog: [v0.2.0-alpha.1...v0.2.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.2.0-alpha.1...v0.2.0)

### Features

* spec: add support for word_v4 tokenizer ([e50829c](https://github.com/turbopuffer/turbopuffer-csharp/commit/e50829c9c911e84e1800edd6f3af5453ab35bdbd))

## 0.2.0-alpha.1 (2026-06-02)

Full Changelog: [v0.1.3...v0.2.0-alpha.1](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.3...v0.2.0-alpha.1)

### Features

* openapi: spec for `rerank_by: ["RRF"]` ([cd78073](https://github.com/turbopuffer/turbopuffer-csharp/commit/cd7807312dd48b40b1bc04bb4129286d8487dff2))
* rename /docs/auth to /docs/overview ([88a33ca](https://github.com/turbopuffer/turbopuffer-csharp/commit/88a33cafb36f0878ecfe6a6b4cb7dbb03ca15c74))
* spec: add SDK support for native embedding ([5ba7cef](https://github.com/turbopuffer/turbopuffer-csharp/commit/5ba7cef472a910ae52463fd08ae46507676c6814))


### Bug Fixes

* **csharp:** resolve ambiguity in parsing query strings ([7681160](https://github.com/turbopuffer/turbopuffer-csharp/commit/76811605050bb3cf52d5c97ba0b36b029c7c23bd))
* type rerank_by parameter as RerankBy ([#33](https://github.com/turbopuffer/turbopuffer-csharp/issues/33)) ([584393a](https://github.com/turbopuffer/turbopuffer-csharp/commit/584393a203657dac504466810948eb2ea31a6b4d))


### Chores

* bump apigen ([#31](https://github.com/turbopuffer/turbopuffer-csharp/issues/31)) ([325de9c](https://github.com/turbopuffer/turbopuffer-csharp/commit/325de9c7f750c89982220d6192a078dc908dc8a0))
* fix API docs links ([#30](https://github.com/turbopuffer/turbopuffer-csharp/issues/30)) ([c2f538f](https://github.com/turbopuffer/turbopuffer-csharp/commit/c2f538fc3847f29e73c24b282076eac6e15cff30))

## 0.1.3 (2026-05-25)

Full Changelog: [v0.1.2...v0.1.3](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.2...v0.1.3)

### Features

* add non-null accessors to multi-query Result ([#27](https://github.com/turbopuffer/turbopuffer-csharp/issues/27)) ([819f82e](https://github.com/turbopuffer/turbopuffer-csharp/commit/819f82eea09941e78378125b94a0c6457b08c5cf))

## 0.1.2 (2026-05-25)

Full Changelog: [v0.1.1...v0.1.2](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.1...v0.1.2)

### Features

* add non-null accessors to NamespaceQueryResponse ([#25](https://github.com/turbopuffer/turbopuffer-csharp/issues/25)) ([adb9528](https://github.com/turbopuffer/turbopuffer-csharp/commit/adb95284bfac043f6229fc924edd029803fcca91))

## 0.1.1 (2026-05-25)

Full Changelog: [v0.1.0...v0.1.1](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0...v0.1.1)

### Features

* use Row for AggregationGroups ([#23](https://github.com/turbopuffer/turbopuffer-csharp/issues/23)) ([f6e79ba](https://github.com/turbopuffer/turbopuffer-csharp/commit/f6e79ba038a7e780a7f5190355cd0bdc602960a6))

## 0.1.0 (2026-05-25)

Full Changelog: [v0.1.0-alpha.7...v0.1.0](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.7...v0.1.0)

### Features

* add typed Get/TryGet to Row and Columns ([#19](https://github.com/turbopuffer/turbopuffer-csharp/issues/19)) ([4ae2e30](https://github.com/turbopuffer/turbopuffer-csharp/commit/4ae2e300929ce478a597c5247b88aa30b3d560f0))
* emit generic factories for `Filter.In` and similar variants ([#21](https://github.com/turbopuffer/turbopuffer-csharp/issues/21)) ([f6f1afc](https://github.com/turbopuffer/turbopuffer-csharp/commit/f6f1afcd5425ac2fc3fceea935717fcdcceedbf3))
* spec: force generation of FuzzyParams stainless models ([86b3cc9](https://github.com/turbopuffer/turbopuffer-csharp/commit/86b3cc96763035051ba0751bf125dc64579b7bfe))
* use Row for PatchByFilter.Patch ([#22](https://github.com/turbopuffer/turbopuffer-csharp/issues/22)) ([54b5f13](https://github.com/turbopuffer/turbopuffer-csharp/commit/54b5f13c3ebb4f8ca56c595661a1a044ba99d4ff))

## 0.1.0-alpha.7 (2026-05-19)

Full Changelog: [v0.1.0-alpha.6...v0.1.0-alpha.7](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.6...v0.1.0-alpha.7)

### Bug Fixes

* wrap CopyFrom request body in copy_from_namespace ([#17](https://github.com/turbopuffer/turbopuffer-csharp/issues/17)) ([a581ad3](https://github.com/turbopuffer/turbopuffer-csharp/commit/a581ad3e0c2ff3ad0d76f781687aaf1af462efdd))

## 0.1.0-alpha.6 (2026-05-18)

Full Changelog: [v0.1.0-alpha.5...v0.1.0-alpha.6](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.5...v0.1.0-alpha.6)

### Features

* add toggleable request and response compression ([#13](https://github.com/turbopuffer/turbopuffer-csharp/issues/13)) ([05b4c40](https://github.com/turbopuffer/turbopuffer-csharp/commit/05b4c40787c90e56078beaf55a0bb266f36ec69f))
* spec: rename csharp SDK package to Turbopuffer ([29fe3cd](https://github.com/turbopuffer/turbopuffer-csharp/commit/29fe3cd9722e1449227279b216e85080dd6d89cc))


### Bug Fixes

* serialize boxed apigen subtypes correctly ([#16](https://github.com/turbopuffer/turbopuffer-csharp/issues/16)) ([604552c](https://github.com/turbopuffer/turbopuffer-csharp/commit/604552c5b27e9fbcc398689ebdf4d808ec0c330c))
* wrap BranchFrom request body in branch_from_namespace ([#14](https://github.com/turbopuffer/turbopuffer-csharp/issues/14)) ([cef1e6c](https://github.com/turbopuffer/turbopuffer-csharp/commit/cef1e6c17de8dc273b76ed04a84fc4accff869c1))

## 0.1.0-alpha.5 (2026-05-18)

Full Changelog: [v0.1.0-alpha.4...v0.1.0-alpha.5](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.4...v0.1.0-alpha.5)

### Bug Fixes

* type write filter/condition params as Filter instead of JsonElement ([af0a133](https://github.com/turbopuffer/turbopuffer-csharp/commit/af0a13399b06328fbb06d5ebf2ebb2bfaa7067bc))

## 0.1.0-alpha.4 (2026-05-18)

Full Changelog: [v0.1.0-alpha.3...v0.1.0-alpha.4](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.3...v0.1.0-alpha.4)

### Bug Fixes

* improve ergonomics of custom types ([7165003](https://github.com/turbopuffer/turbopuffer-csharp/commit/71650031d5dd97bfb8a65801d523816c3c5dbea5))


### Documentation

* fix README API usage and strip header tag for NuGet ([#10](https://github.com/turbopuffer/turbopuffer-csharp/issues/10)) ([e07d83b](https://github.com/turbopuffer/turbopuffer-csharp/commit/e07d83bc9f60240288cb56943cbf1869ecdea87c))

## 0.1.0-alpha.3 (2026-05-18)

Full Changelog: [v0.1.0-alpha.2...v0.1.0-alpha.3](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.2...v0.1.0-alpha.3)

### Features

* spec: rename C# package to Turbopuffer.Client ([f749a74](https://github.com/turbopuffer/turbopuffer-csharp/commit/f749a749a72d08b41074c24df15deb8a54d16753))

## 0.1.0-alpha.2 (2026-05-18)

Full Changelog: [v0.1.0-alpha.1...v0.1.0-alpha.2](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.1.0-alpha.1...v0.1.0-alpha.2)

### Features

* publish csharp ([b2b5204](https://github.com/turbopuffer/turbopuffer-csharp/commit/b2b52043d550cfe3f783675d4e76ad68191f6aee))

## 0.1.0-alpha.1 (2026-05-18)

Full Changelog: [v0.0.1...v0.1.0-alpha.1](https://github.com/turbopuffer/turbopuffer-csharp/compare/v0.0.1...v0.1.0-alpha.1)

### Features

* spec: add C# stainless target ([2c15956](https://github.com/turbopuffer/turbopuffer-csharp/commit/2c15956e1e677c26acac66fbc5b6c2d0438e35ff))


### Bug Fixes

* add C# ports of the Java examples ([c3badb3](https://github.com/turbopuffer/turbopuffer-csharp/commit/c3badb32fdb05c21c406ce9d09185416497f7f27))
* bring to parity with other languages' client libraries ([3e159ae](https://github.com/turbopuffer/turbopuffer-csharp/commit/3e159ae3be32e97c1efe79afbbdb23facdf32057))
