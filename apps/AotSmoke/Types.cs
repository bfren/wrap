// Wrap: Test Apps
// Copyright (c) bfren - licensed under https://mit.bfren.dev/2019

using System.Text.Json;
using System.Text.Json.Serialization;
using Wrap;
using Wrap.Ids;
using Wrap.Json;

namespace AotSmoke;

[JsonConverter(typeof(MonadJsonConverter<ProductId, int>))]
public sealed record class ProductId : IntId<ProductId>;

public sealed record class Product(ProductId Id, Maybe<string> Name, Maybe<string> Colour);

public sealed record class Price(string Name, int Cost);

[JsonSerializable(typeof(Product))]
[JsonSerializable(typeof(Failure))]
[JsonSerializable(typeof(Result<int>))]
[JsonSerializable(typeof(JsonElement))]
[JsonSerializable(typeof(int))]
[JsonSerializable(typeof(string))]
public partial class AotJsonContext : JsonSerializerContext;
