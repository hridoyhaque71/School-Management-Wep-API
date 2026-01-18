namespace SchoolManagement.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class initial : DbMigration
    {
        public override void Up()
        {
            CreateTable(
                "dbo.Schools",
                c => new
                    {
                        SchoolId = c.Int(nullable: false, identity: true),
                        SchoolCode = c.String(),
                        SchoolName = c.String(),
                        IsOpen = c.Boolean(nullable: false),
                        SchoolImageUrl = c.String(),
                    })
                .PrimaryKey(t => t.SchoolId);
            
            CreateTable(
                "dbo.TeacherDetails",
                c => new
                    {
                        TeacherDetailsId = c.Int(nullable: false, identity: true),
                        TeacherId = c.Int(nullable: false),
                        SchoolId = c.Int(nullable: false),
                    })
                .PrimaryKey(t => t.TeacherDetailsId)
                .ForeignKey("dbo.Schools", t => t.SchoolId, cascadeDelete: true)
                .Index(t => t.SchoolId);
            
            CreateTable(
                "dbo.Teachers",
                c => new
                    {
                        TeacherId = c.Int(nullable: false, identity: true),
                        TeacherName = c.String(),
                        Salary = c.Decimal(nullable: false, precision: 18, scale: 2),
                    })
                .PrimaryKey(t => t.TeacherId);
            
        }
        
        public override void Down()
        {
            DropForeignKey("dbo.TeacherDetails", "SchoolId", "dbo.Schools");
            DropIndex("dbo.TeacherDetails", new[] { "SchoolId" });
            DropTable("dbo.Teachers");
            DropTable("dbo.TeacherDetails");
            DropTable("dbo.Schools");
        }
    }
}
