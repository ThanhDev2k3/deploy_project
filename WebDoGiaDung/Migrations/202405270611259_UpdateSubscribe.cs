namespace WebDoGiaDung.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class UpdateSubscribe : DbMigration
    {
        public override void Up()
        {
            AlterColumn("dbo.Subscribes", "Email", c => c.String(nullable: false));
        }
        
        public override void Down()
        {
            AlterColumn("dbo.Subscribes", "Email", c => c.String());
        }
    }
}
