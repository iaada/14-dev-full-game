using System.Threading;
using System.Threading.Tasks;

namespace Content.Server.NPC.HTN.PrimitiveTasks.Operators;

/// <summary>
/// Sets a key in the <see cref="NPCBlackboard"/> equal to another key in the blackboard.
/// </summary>
/// <remarks>
/// Useful for when you have a constant value like from <see cref="NPCBlackboard.BlackboardDefaults"/> you want to use sometimes, but not always.
/// </remarks>
public sealed partial class DuplicateKey : HTNOperator
{
    [Dependency] private IEntityManager _entManager = default!;

    /// <summary>
    /// The key we're copying from.
    /// </summary>
    [DataField(required: true)]
    public string SourceKey;

    /// <summary>
    /// The key we're copying to.
    /// </summary>
    [DataField(required: true)]
    public string DestinationKey;

    public override async Task<(bool Valid, Dictionary<string, object>? Effects)> Plan(NPCBlackboard blackboard,
        CancellationToken cancelToken)
    {
        if (!blackboard.TryGetValue<object>(SourceKey, out var value, _entManager))
            return (false, null);

        return (
            true,
            new Dictionary<string, object>
            {
                { DestinationKey, value }
            }
        );
    }
}
