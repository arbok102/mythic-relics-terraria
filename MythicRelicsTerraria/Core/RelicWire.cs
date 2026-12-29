using System;
using System.IO;
using System.Numerics;
using System.Text;
using System.Collections.Generic;

namespace MythicRelicsTerraria.Core;

public enum RelicMessage : byte { Hello, Preferences, Rebirth, BarrierHit, Snapshot, Interaction, TimerUsed, Workbench, VaultChunk, Training, TrainingSync }
public enum TrainingOperation : byte { Invest, InvestAll, Reset, Automatic, ConvertExperience, Activate, Select, Research }
public enum RelicInteraction : byte { Offer, Accept, Cancel, SelectMorph, State, MorphState, Bestiary }
public sealed record RelicPacket(RelicMessage Kind, byte Player, int Sequence = 0,
    Guid Identity = default, BigInteger DisabledMask = default, SurvivalSnapshot State = default,
    int Damage = 0, int LifeBefore = 0, bool Dodgeable = true,
    RelicInteraction Operation = default, int Target = -1, int Argument = -1,
    int Effect = -1, int Duration = 0, int[] Timers = null, WorkbenchCommand Command = default, byte[] Body = null, string[] Captures = null);

public static class RelicWire
{
    private static byte[] ReadExact(BinaryReader reader,int count){byte[] bytes=reader.ReadBytes(count);if(bytes.Length!=count)throw new EndOfStreamException();return bytes;}
    public const byte Version = 6;
    public static void Write(BinaryWriter writer, RelicPacket packet)
    {
        writer.Write(Version); writer.Write((byte)packet.Kind); writer.Write(packet.Player);
        switch (packet.Kind)
        {
            case RelicMessage.Hello:
                writer.Write(packet.Identity.ToByteArray()); WriteFlags(writer, packet.DisabledMask);
                WriteState(writer, packet.State); WriteTimers(writer, packet.Timers); WriteKeys(writer, packet.Captures); break;
            case RelicMessage.Preferences: WriteFlags(writer, packet.DisabledMask); break;
            case RelicMessage.Rebirth: writer.Write(packet.Sequence); break;
            case RelicMessage.BarrierHit:
                writer.Write(packet.Sequence); writer.Write(packet.Damage); writer.Write(packet.LifeBefore);
                writer.Write(packet.Dodgeable); break;
            case RelicMessage.Snapshot:
                writer.Write(packet.Sequence); WriteFlags(writer, packet.DisabledMask); WriteState(writer, packet.State); WriteTimers(writer, packet.Timers); break;
            case RelicMessage.Interaction:
                writer.Write((byte)packet.Operation); writer.Write(packet.Target); writer.Write(packet.Argument); break;
            case RelicMessage.TimerUsed: writer.Write(packet.Effect); writer.Write(packet.Duration); break;
            case RelicMessage.Workbench:
                var c = packet.Command;
                writer.Write((byte)c.Workbench); writer.Write((byte)c.Operation); writer.Write(c.Revision);
                writer.Write(c.InventorySlot); writer.Write(c.Slot); writer.Write(c.Option);
                writer.Write(c.ExpectedType); writer.Write(c.ExpectedPrefix); writer.Write(c.ExpectedStack); writer.Write(c.Stamp);writer.Write(c.LivingIdentity.ToByteArray()); break;
            case RelicMessage.VaultChunk:
                writer.Write(packet.Sequence); writer.Write(packet.Target); writer.Write(packet.Argument);
                if (packet.Body == null || packet.Body.Length > 9000) throw new InvalidDataException("Invalid vault chunk.");
                writer.Write((ushort)packet.Body.Length); writer.Write(packet.Body); break;
            case RelicMessage.Training:
                writer.Write(packet.Sequence);writer.Write(packet.Identity.ToByteArray());writer.Write(packet.Target);writer.Write(packet.Argument);writer.Write(packet.Effect);break;
            case RelicMessage.TrainingSync:
                if(packet.Body==null||packet.Body.Length>48000)throw new InvalidDataException("Invalid training snapshot");
                writer.Write((ushort)packet.Body.Length);writer.Write(packet.Body);break;
            default: throw new InvalidDataException("Unknown relic message.");
        }
    }
    private static void WriteKeys(BinaryWriter writer, string[] keys)
    {
        var parts = new List<byte[]>(); int total = 0;
        if (keys != null) foreach (string key in keys)
        {
            byte[] bytes = Encoding.UTF8.GetBytes(key);
            if (bytes.Length < 1 || bytes.Length > 192) continue;
            if (parts.Count == 4096 || total + bytes.Length + 1 > 48000) break;
            parts.Add(bytes); total += bytes.Length + 1;
        }
        writer.Write((ushort)parts.Count);
        foreach (byte[] bytes in parts) { writer.Write((byte)bytes.Length); writer.Write(bytes); }
    }
    private static string[] ReadKeys(BinaryReader reader)
    {
        int count = reader.ReadUInt16(); if (count > 4096) throw new InvalidDataException("Too many creature keys.");
        if (count == 0) return null;
        var result = new string[count]; int total = 0;
        for (int i = 0; i < count; i++) { int length = reader.ReadByte(); total += length + 1; if (total > 48000 || length < 1 || length > 192) throw new InvalidDataException("Invalid creature key length."); byte[] bytes = reader.ReadBytes(length); if (bytes.Length != length) throw new EndOfStreamException(); result[i] = Encoding.UTF8.GetString(bytes); }
        return result;
    }
    private static void WriteTimers(BinaryWriter writer, int[] timers)
    {
        int count = 0;
        if (timers != null) for (int i = 0; i < Math.Min(timers.Length, EffectCatalog.All.Count); i++) if (timers[i] > 0) count++;
        writer.Write((ushort)count);
        if (timers != null) for (int i = 0; i < Math.Min(timers.Length, EffectCatalog.All.Count); i++)
            if (timers[i] > 0) { writer.Write((ushort)i); writer.Write(timers[i]); }
    }
    private static int[] ReadTimers(BinaryReader reader)
    {
        int count = reader.ReadUInt16();
        if (count > EffectCatalog.All.Count) throw new InvalidDataException("Too many timers.");
        if (count == 0) return null;
        int[] result = new int[EffectCatalog.All.Count];
        for (int i = 0; i < count; i++)
        {
            int id = reader.ReadUInt16(), ticks = reader.ReadInt32();
            if (id >= result.Length || ticks < 1 || ticks > 36000 || result[id] != 0) throw new InvalidDataException("Invalid timer entry.");
            result[id] = ticks;
        }
        return result;
    }
    private static void WriteFlags(BinaryWriter writer, BigInteger flags)
    {
        if (flags.Sign < 0) throw new InvalidDataException("Negative effect flags.");
        byte[] bytes = flags.ToByteArray(isUnsigned: true);
        if (bytes.Length > (EffectCatalog.All.Count + 7) / 8) throw new InvalidDataException("Oversized effect flags.");
        writer.Write((ushort)bytes.Length); writer.Write(bytes);
    }
    private static BigInteger ReadFlags(BinaryReader reader)
    {
        int length = reader.ReadUInt16();
        if (length < 1 || length > (EffectCatalog.All.Count + 7) / 8) throw new InvalidDataException("Invalid effect flag length.");
        byte[] bytes = reader.ReadBytes(length);
        if (bytes.Length != length) throw new EndOfStreamException();
        BigInteger flags = new(bytes, isUnsigned: true);
        if ((flags & ~EffectCatalog.KnownMask) != 0) throw new InvalidDataException("Unknown effect flags.");
        return flags;
    }
    private static void WriteState(BinaryWriter writer, SurvivalSnapshot state)
    {
        writer.Write(state.PhoenixTicks); writer.Write(state.GiantTicks);
        writer.Write(state.Barrier); writer.Write(state.BarrierTicks);
    }
    private static SurvivalSnapshot ReadState(BinaryReader reader)
    {
        var s = new SurvivalSnapshot(reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32());
        if (s.PhoenixTicks < 0 || s.PhoenixTicks > SurvivalState.PhoenixDuration ||
            s.GiantTicks < 0 || s.GiantTicks > SurvivalState.GiantDuration ||
            s.Barrier < 0 || s.Barrier > SurvivalState.MaxSupportedLife / 5 ||
            s.BarrierTicks < 0 || s.BarrierTicks > SurvivalState.BarrierDuration)
            throw new InvalidDataException("Invalid survival state.");
        return s;
    }
    public static RelicPacket Read(BinaryReader reader)
    {
        if (reader.ReadByte() != Version) throw new InvalidDataException("Unsupported relic protocol.");
        var kind = (RelicMessage)reader.ReadByte();
        byte player = reader.ReadByte();
        if (player == 255) throw new InvalidDataException("Invalid player slot.");
        RelicPacket packet;
        switch (kind)
        {
            case RelicMessage.Hello:
                byte[] bytes = reader.ReadBytes(16);
                if (bytes.Length != 16) throw new EndOfStreamException();
                var identity = new Guid(bytes);
                if (identity == Guid.Empty) throw new InvalidDataException("Missing character identity.");
                packet = new(kind, player, Identity: identity, DisabledMask: ReadFlags(reader), State: ReadState(reader), Timers: ReadTimers(reader), Captures: ReadKeys(reader)); break;
            case RelicMessage.Preferences: packet = new(kind, player, DisabledMask: ReadFlags(reader)); break;
            case RelicMessage.Rebirth: packet = new(kind, player, reader.ReadInt32()); break;
            case RelicMessage.BarrierHit:
                packet = new(kind, player, reader.ReadInt32(), Damage: reader.ReadInt32(),
                    LifeBefore: reader.ReadInt32(), Dodgeable: reader.ReadBoolean());
                if (packet.Damage <= 0 || packet.LifeBefore <= 0 || packet.LifeBefore > SurvivalState.MaxSupportedLife)
                    throw new InvalidDataException("Invalid barrier hit.");
                break;
            case RelicMessage.Snapshot:
                int sequence = reader.ReadInt32();
                BigInteger disabled = ReadFlags(reader);
                packet = new(kind, player, sequence, DisabledMask: disabled, State: ReadState(reader), Timers: ReadTimers(reader)); break;
            case RelicMessage.Interaction:
                packet = new(kind, player, Operation: (RelicInteraction)reader.ReadByte(), Target: reader.ReadInt32(), Argument: reader.ReadInt32());
                if ((byte)packet.Operation > (byte)RelicInteraction.Bestiary || packet.Target < -1 || packet.Target > 65535 ||
                    packet.Argument < -1 || packet.Argument > 65535) throw new InvalidDataException("Invalid relic interaction.");
                break;
            case RelicMessage.TimerUsed:
                packet = new(kind, player, Effect: reader.ReadInt32(), Duration: reader.ReadInt32());
                if (packet.Effect < 0 || packet.Effect >= EffectCatalog.All.Count || packet.Duration < 1 || packet.Duration > 36000)
                    throw new InvalidDataException("Invalid timer use.");
                break;
            case RelicMessage.Workbench:
                var command = new WorkbenchCommand((RelicWorkbench)reader.ReadByte(), (WorkbenchOperation)reader.ReadByte(),
                    reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadInt32(), reader.ReadUInt64(),new Guid(ReadExact(reader,16)));
                if (!WorkbenchRules.Valid(command)) throw new InvalidDataException("Invalid workbench command.");
                packet = new(kind, player, Command: command); break;
            case RelicMessage.VaultChunk:
                int transfer = reader.ReadInt32(), index = reader.ReadInt32(), chunks = reader.ReadInt32(), length = reader.ReadUInt16();
                if (transfer < 0 || chunks < 1 || chunks > 128 || index < 0 || index >= chunks || length > 9000) throw new InvalidDataException("Invalid vault chunk.");
                byte[] body = reader.ReadBytes(length); if (body.Length != length) throw new EndOfStreamException();
                packet = new(kind, player, transfer, Target: index, Argument: chunks, Body: body); break;
            case RelicMessage.Training:
                int trainingSequence=reader.ReadInt32();byte[] identityBytes=reader.ReadBytes(16);if(identityBytes.Length!=16)throw new EndOfStreamException();
                var trainingId=new Guid(identityBytes);int operation=reader.ReadInt32(),node=reader.ReadInt32(),source=reader.ReadInt32();
                if(trainingSequence<=0||trainingId==Guid.Empty||operation<0||operation>(int)TrainingOperation.Research||node<0||node>255||source<0||source>=Enum.GetValues<RelicId>().Length)throw new InvalidDataException("Invalid training request");
                packet=new(kind,player,Sequence:trainingSequence,Identity:trainingId,Target:operation,Argument:node,Effect:source);break;
            case RelicMessage.TrainingSync:
                int payloadLength=reader.ReadUInt16();if(payloadLength>48000)throw new InvalidDataException("Oversized training snapshot");
                byte[] payload=reader.ReadBytes(payloadLength);if(payload.Length!=payloadLength)throw new EndOfStreamException();
                packet=new(kind,player,Body:payload);break;
            default: throw new InvalidDataException("Unknown relic message.");
        }
        if (packet.Sequence < 0 || (packet.DisabledMask & ~EffectCatalog.KnownMask) != 0)
            throw new InvalidDataException("Invalid sequence or effect flags.");
        return packet;
    }
}
