using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class SeedDynamicReportEnums : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
SET IDENTITY_INSERT [dbo].[SystemEnums] ON;
INSERT INTO [dbo].[SystemEnums] ([Id],[ParentId],[Code],[Name],[Title],[DisplayOrder],[IsActive],[IsSystem],[CreateDate],[CreatedBy],[IsDeleted]) VALUES
(20001,NULL,20001,N'ReportFieldType',N'نوع فیلد گزارش',1,1,1,GETDATE(),0,0),
(20002,20001,20002,N'Number',N'عددی',1,1,1,GETDATE(),0,0),
(20003,20001,20003,N'Text',N'متن',2,1,1,GETDATE(),0,0),
(20004,20001,20004,N'TextArea',N'متن چندخطی',3,1,1,GETDATE(),0,0),
(20005,20001,20005,N'Boolean',N'بله/خیر',4,1,1,GETDATE(),0,0),
(20006,20001,20006,N'Date',N'تاریخ',5,1,1,GETDATE(),0,0),
(20007,20001,20007,N'Time',N'زمان',6,1,1,GETDATE(),0,0),
(20008,20001,20008,N'Select',N'انتخابی',7,1,1,GETDATE(),0,0),
(20009,20001,20009,N'MultiSelect',N'چندانتخابی',8,1,1,GETDATE(),0,0),
(20100,NULL,20100,N'ReportFieldScope',N'دامنه فیلد گزارش',2,1,1,GETDATE(),0,0),
(20101,20100,20101,N'ReportLevel',N'سطح گزارش',1,1,1,GETDATE(),0,0),
(20102,20100,20102,N'UnitLevel',N'سطح واحد',2,1,1,GETDATE(),0,0),
(20103,20100,20103,N'GlobalEquipment',N'تجهیزات مشترک',3,1,1,GETDATE(),0,0),
(20200,NULL,20200,N'ReportActivityType',N'نوع فعالیت گزارش',3,1,1,GETDATE(),0,0),
(20201,20200,20201,N'Operation',N'عملیات',1,1,1,GETDATE(),0,0),
(20202,20200,20202,N'Inspection',N'بازرسی',2,1,1,GETDATE(),0,0),
(20203,20200,20203,N'Maintenance',N'نگهداری',3,1,1,GETDATE(),0,0),
(20204,20200,20204,N'Test',N'تست',4,1,1,GETDATE(),0,0),
(20205,20200,20205,N'Cleaning',N'تمیزکاری',5,1,1,GETDATE(),0,0),
(20206,20200,20206,N'Measurement',N'اندازه‌گیری',6,1,1,GETDATE(),0,0);
SET IDENTITY_INSERT [dbo].[SystemEnums] OFF;
");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"DELETE FROM [dbo].[SystemEnums] WHERE [Id] BETWEEN 20001 AND 20206;");
        }
    }
}
