using AlMamoun.Domain.Messaging;
using AlMamoun.Infrastructure.DataAccess.Schema;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using Microsoft.EntityFrameworkCore;

namespace AlMamoun.Infrastructure.DataAccess.Configurations;

// مطابقة كيانات المجلد Messaging مع جداولها.

public class MessageConfiguration : IEntityTypeConfiguration<Message>
{
    public void Configure(EntityTypeBuilder<Message> builder)
    {
        builder.ToTable("MsgHeader000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Number, "Number", "float", "(0)");
        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.Sender, "Sender", "uniqueidentifier", "0x00");
        builder.Column(x => x.Body, "Body", "nvarchar(4000)", "''");
        builder.Column(x => x.Title, "Title", "nvarchar(250)", "''");
        builder.Column(x => x.SendDate, "SendDate", "datetime", "'1/1/1980'");
        builder.Column(x => x.Priority, "Priority", "int", "(0)");
        builder.Column(x => x.Type, "Type", "int", "(0)");

        builder.HasIndex(x => x.Number, "MsgHeader000_ndx_304");
        builder.HasIndex(x => x.Sender, "MsgHeader000_ndx_305");
        builder.HasIndex(x => x.Title, "MsgHeader000_ndx_306");
        builder.HasIndex(x => x.SendDate, "MsgHeader000_ndx_307");
        builder.HasIndex(x => x.Priority, "MsgHeader000_ndx_308");
        builder.HasIndex(x => x.Type, "MsgHeader000_ndx_309");
    }
}

public class MessageLogConfiguration : IEntityTypeConfiguration<MessageLog>
{
    public void Configure(EntityTypeBuilder<MessageLog> builder)
    {
        builder.ToTable("UserMessagesLog000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Action, "Action", "int", "(0)");
        builder.Column(x => x.ActionTime, "ActionTime", "datetime", "getdate()");
        builder.Column(x => x.MessageId, "MessageGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Notes, "Notes", "nvarchar(250)", "''");
    }
}

public class MessageRecipientConfiguration : IEntityTypeConfiguration<MessageRecipient>
{
    public void Configure(EntityTypeBuilder<MessageRecipient> builder)
    {
        builder.ToTable("MsgDetail000");
        builder.HasKey(x => x.Id);
        builder.WithoutPrimaryKey();

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.MsgId, "MsgGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverId, "ReciverGUID", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReadStatus, "ReadStatus", "int", "(0)");
    }
}

public class ReceivedMessageConfiguration : IEntityTypeConfiguration<ReceivedMessage>
{
    public void Configure(EntityTypeBuilder<ReceivedMessage> builder)
    {
        builder.ToTable("ReceivedUserMessage000");
        builder.HasKey(x => x.Id).IsClustered(true);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.ParentId, "ParentGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.ReceiverId, "ReceiverGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
        builder.Column(x => x.IsReplied, "IsReplied", "bit", "(0)");
        builder.Column(x => x.IsRead, "State", "bit", "(0)");
        builder.Column(x => x.ReplyTime, "ReplyTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsForwarded, "IsForwarded", "bit", "(0)");
        builder.Column(x => x.ForwardTime, "ForwardTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsDeleted, "IsDeleted", "bit", "(0)");
        builder.Column(x => x.DeleteTime, "DeleteTime", "datetime", "'1/1/1980'");
        builder.Column(x => x.IsCompleted, "IsCompleted", "bit", "(0)");
        builder.Column(x => x.CompletionTime, "CompletionTime", "datetime", "'1/1/1980'");
    }
}

public class SentMessageConfiguration : IEntityTypeConfiguration<SentMessage>
{
    public void Configure(EntityTypeBuilder<SentMessage> builder)
    {
        builder.ToTable("SentUserMessage000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SenderUserId, "SenderGuid", "uniqueidentifier", "0x00");
        builder.Column(x => x.Subject, "Subject", "nvarchar(500)", "''");
        builder.Column(x => x.Body, "Body", "nvarchar(4000)", "''");
        builder.Column(x => x.SendTime, "SendTime", "datetime", "getdate()");
        builder.Column(x => x.Priority, "Priority", "int", "(1)");
        builder.Column(x => x.Status, "Status", "bit", "(0)");
        builder.Column(x => x.ContentType, "ContentType", "int", "(1)");
        builder.Column(x => x.Flag, "Flag", "int", "(0)");
    }
}

public class MessageViewConfiguration : IEntityTypeConfiguration<MessageView>
{
    public void Configure(EntityTypeBuilder<MessageView> builder)
    {
        builder.ToTable("UserMessagesProfile000");
        builder.HasKey(x => x.Id).IsClustered(false);

        builder.Column(x => x.Id, "GUID", "uniqueidentifier", "newid()", nullable: false).IsRowGuid();
        builder.Column(x => x.SenderUserId, "FilterBySender", "uniqueidentifier", "0x00");
        builder.Column(x => x.Days, "FilterMessagesSentFrom", "int", "(5)");
        builder.Column(x => x.Flags, "FilterByRecieverFlag", "int", "(65535)");
        builder.Column(x => x.SenderFlags, "FilterBySenderFlag", "int", "(65535)");
        builder.Column(x => x.Kinds, "FilterByType", "int", "(65535)");
        builder.Column(x => x.Priorities, "FilterByPriority", "int", "(65535)");
        builder.Column(x => x.ReadStates, "FilterByStatus", "int", "(65535)");
        builder.Column(x => x.SortBy, "SortBy", "nvarchar(500)", "'SentTime'");
        builder.Column(x => x.Responses, "FilterByAction", "int", "(0)");
        builder.Column(x => x.UserId, "UserGuid", "uniqueidentifier", "0x00");
    }
}
