namespace EntityCodeFirst.Migrations
{
    using EntityCodeFirst.Entity;
    using System;
    using System.Data.Entity.Migrations;
    
    public partial class KategoriAdToKategoriİsimInKategorisTable : DbMigration
    {
        public override void Up()
        {
            AddColumn("dbo.Kategoris", "KategoriAd", c => c.String());
            Sql("Update Kategoris Set KategoriAd=Kategoriİsim");
            DropColumn("dbo.Kategoris", "KategoriAd");
        }
        
        public override void Down()
        {
            AddColumn("dbo.Kategoris", "KategoriAd", c => c.String());
            Sql("Update Kategoris Set Kategoriİsim=KategoriAd");
            DropColumn("dbo.Kategoris", "KategoriAd");


        }
    }
}
