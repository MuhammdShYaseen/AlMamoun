namespace AlMamoun.Contracts.DTOs.Settings;

/// <param name="Path">مسار الملف على السيرفر كما هو محفوظ في القاعدة.</param>
public sealed record PictureResponse(Guid Id, string FileName, string Path);

/// <summary>ملف الصورة. على المستدعي إغلاق الـ Stream.</summary>
public sealed record PictureFile(string FileName, Stream Content);
