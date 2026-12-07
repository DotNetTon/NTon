using System.Text.Json.Serialization;
using NTon.TLB;
using NTon.TLB.Json;

namespace NTon.Base.TLB.Blocks;

[JsonPolymorphic(TypeDiscriminatorPropertyName = JsonPolymorphicSchemaDiscriminator.Name)]
[JsonDerivedType(typeof(PrevBlockInfo), "prev_blk_info")]
[JsonDerivedType(typeof(PrevBlocksInfo), "prev_blks_info")]
public interface IBlockPrevInfo : ITLBSchema;