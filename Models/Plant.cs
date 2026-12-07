
namespace PlantCareSystem.Models
{
    public class Plant
    {
        /*
         *  盆栽-数据库实体类
         */
        
        //盆栽id
        public int PlantId { get; set; }

        //所属用户id
        public int UserId { get; set; }

        //盆栽名称
        public string Name { get; set; }

        //品种
        public string Variety { get; set; }

        //摆放位置
        public string Location { get; set; }

        //购买时间
        public DateTime? BuyDate { get; set; }

        //养护备注，如喜光、怕涝
        public string Remark { get; set; }

        //创建时间
        public DateTime CreateTime { get; set; }

        //图片链接
        public string ImageUrl { get; set; }
    }
}
