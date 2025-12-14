namespace SkykBooking_FW.Migrations
{
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class AddFareClassToDatVe : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.DatVe", "HangVeDaChon", c => c.String(nullable: false, maxLength: 50));
            AddColumn("dbo.DatVe", "GiaVeHang", c => c.Decimal(nullable: false, precision: 18, scale: 2));
        }
        
        public override void Down()
        {
            DropColumn("dbo.DatVe", "GiaVeHang");
            DropColumn("dbo.DatVe", "HangVeDaChon");
        }
    }
}
