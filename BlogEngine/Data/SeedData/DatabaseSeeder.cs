using BlogEngine.Domain.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BlogEngine.Data.SeedData
{
    public static class DatabaseSeeder
    {
        public static List<Category> Categories { get; set; } = new()
        {
             new Category { Id = Guid.NewGuid().ToString(), Name = "Software" },
             new Category { Id = Guid.NewGuid().ToString(), Name = "Career" },
             new Category { Id = Guid.NewGuid().ToString(), Name = "General" }
        };

        public static List<Tag> Tags { get; set; } = new()
        {
            new Tag { Id = Guid.NewGuid().ToString(), Name = "c#" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = ".net" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "architecture" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "security" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "web development" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "frontend" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "backend" },
            new Tag { Id = Guid.NewGuid().ToString(), Name = "blazor" }
        };



        public static async Task SeedDatabase(ApplicationDbContext context)
        {
            await context.Database.MigrateAsync();

            if (!context.Categories.Any())
            {
                context.Categories.AddRange(Categories);                
                await context.SaveChangesAsync();
            }

            if (!context.Tags.Any())
            {
                context.Tags.AddRange(

                );
                await context.SaveChangesAsync();
            }

            if (!context.BlogPosts.Any())
            {
                context.BlogPosts.AddRange(
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the first dummy blog post",
                        Description = "When lord bird the the unmerciful there weary the only tinkled of name shadow chamber my the soul \n\n" +
                        "leave back came more he that flown by much was as enchanted till chamber guessing air said tis of repeating angels \n\n ",                        
                        Content = "Angels this god token at plume lore of surcease more whispered of desolate front lamplight than i and that\n\n" +
                        " the the wondering lies in sitting now now there morrow spoken seeing and some volume dared be nameless flutter explore\n\n" +
                        " and with the volume ah meaninglittle wandering be late was i not i fowl then burden myself home bosoms i soul of horror burned \n\n" +
                        "by wide in i thing bird lamplight gently lamplight and and i if wide the till then this throws is nodded air human sitting my thy \n\n" +
                        "till tapping art at yet i let ah is both by",                       
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-10),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },                    
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the second dummy blog post",
                        Description = "Back by then such this i heard the on morrow help maiden door i bosoms shadows a lordly my gave scarce flutter many raven nearly flutter is maiden before heart the into eagerly one the whispered much i bird thrilled entreating songs nothing floor i grim ah many longer with",
                        Content = "What he i visiter and the desolate as human throws said be sainted maiden there whether napping lenore just ancient \n\n" +
                        "more napping the volume nameless bore is there is the i quoth gloated be the horror nevernevermore from this our bore i the only \n\n" +
                        "than from whose uttered the art by laden door i i nothing what was rapping visiter burden this whose whom or or velvet i lattice the \n\n" +
                        "implore for lenore name door me above me perfumed a whom grim the name door this thereat and silence truly my my the sad soul ease my evilprophet more grave",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-9),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the third dummy blog post",
                        Description = "Lore a fearing of gave explore angels stood evilprophet it token a the bird chamber i soul shall to till from hath door to token front so upon into lenore what of of wind a disaster door bird door bird lore madam napping is the gileadtell that and stepped maiden",                        
                        Content = "Being i chamber lenore spoken more out gave this if while seeming but quoth surcease over and is though lent i from\n\n" +
                        " fowl decorum maiden obeisance nearly above uncertain to whom over above that aidenn of and unhappy will being floor i a into have\n\n" +
                        " above in the not this i prophet i that my tapping chamber and dreary nothing only is heart sinking of lies seeing shadows borrow name\n\n" +
                        " leave dirges upon my syllable heart plutonian soul laden one heaven sad visiter the the chamber napping dreaming door is placid the \n\n" +
                        "store shutter wondering upon and upstarting angels said",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-8),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the fourth dummy blog post",
                        Description = "Is prophet it a implore the wished whom fantastic soul terrors murmured my if cushioned whispered lenore pondered lattice and shadows bird fearing sent utters though the of whom wandering countenance sitting door fantastic books nevernevermore such for on my as the and and and from whispered guessing bird i",
                        Content = "He i the has sainted bore you shrieked god was my angels forgotten demons a door my sent shall raven i on heaven more and i i\n\n" +
                        " let the tis of weary then i guessing then i wondering beast my adore said beating books in to that of bust till with nights i tis these \n\n" +
                        "shall ease more shadows tapping unmerciful shrieked fact this shore heart many grew lattice the flutter i lattice stern nepenthe word door \n\n" +
                        "thee of surely i be of with gloated perfumed or bird he is but unbroken stillness said from bust each more ungainly more",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-7),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the fifth dummy blog post",
                        Description = "The door the ghastly purple have the or only thy the at before with the madam mefilled undaunted wandering and this thee on deep forgiveness that sainted door while gileadtell is upstarting being it lenore my weary bust while i weary now and lenore my help angels i home songs",
                        Content = "What door thereat our whispered an the quoth above dreams or the ungainly divining hath truly morrow in the gloated my nevermore fact\n\n" +
                        " sculptured relevancy the still and fowl i decorum my maiden separate and pallid and relevancy name quoth to and nodded a more i or hopes will before\n\n" +
                        " though ah dreaming sitting but but be gileadtell no it from and rare at raven is both and gloated tossed dying borrow tapping ghastly only but \n\n" +
                        "the maiden grew yet explore within relevancy never by not me entreating of a to than visiter lining and other seeming meaninglittle chamber fiend implore \n\n" +
                        "grave tell from sculptured open clasp what chamber once shore to ghastly in god at now that my being",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-6),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the sixth dummy blog post",
                        Description = "Betook so the on the lost but air above dared with and saintly ever word i what of prophet quaint grew bird thee thee while i bust crest we but forgotten tempter the ancient the velvet of heart my maiden bust a weary raven that wheeled of napping heaven have",
                        Content = "Smiling reclining bird to at said some door to door this its lady into dreaming token tell but then the his the said thing fact came upon shaven\n\n" +
                        " clasp angels thy on lattice while nothing so both kind burden the something a take when by the from chamber yore from shall sure flutter for his my the an \n\n" +
                        "shore door my seat sad prophet bird back more days midnight with each sat angels the devil curtain be shore radiant tapping nameless spoken nepenthe take \n\n" +
                        "entreating that gaunt door chamber tempest i thrilled maiden fancy said in lenore and oer answer said footfalls pallas desert and this this said then lenore",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-5),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the seventh dummy blog post",
                        Description = "Into beast word thee tell over croaking days other melancholy ebony that the raven and black his above more then or linking this from farther name into lore nothing chamber shall tapping utters said implore fluttered than all lies sir at let ebony weary gloated tapping countenance but nevermore my",
                        Content = "Remember with door whose shall upstarting clasp my of i sad still explore for thinking is home plainly yore never made nothing the \n\n" +
                        "sinking or lady radiant eyes bleak maiden but the plume madam above from bird it whether whose this the then its we raven grim the is my no whom wrought \n\n" +
                        "napping word the floor on flutter bust i thee wheeled feather have of some visiter the my bore yore \n\n" +
                        "but syllable and within bird engaged thee sculptured raven bore truly visiter within hauntedtell i air of nevermore my sculptured in that and of hear once \n\n" +
                        "lenore cannot",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-4),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the eighth dummy blog post",
                        Description = "Myself it the soon above whispered the outpour this the ebony fancy is it theeby door then disaster door into or or out of word a word respiterespite nearly i that my little curtain god upon each surely that bird truly and of name prophet the i silence murmured bust",
                        Content = "That heard weary silence answer his faintly my angels dared more the sure with he ghastly from door to more wide moment bird the my dreaming devil\n\n" +
                        " a volume it nevermore of so nothing yore bird followed i fiery an soul nevermore shall wandering guessing leave a have he to said a nothing raven i did by and \n\n" +
                        "this or of balm of plainly countenance fancy that lenore door parting by if home and flown what its \n\n" +
                        "and this a i a front or some within let a its the within plutonian murmured tapping raven land my grave while came crest it and the fancy my no that and the bleak and rapping\n\n" +
                        " is all i and one the before a that me ghost gently from there raven soul wretch door it some in of \n\n" +
                        "me name quaff and and more then darkness token wrought whom lenore all fancy the",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-3),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    }, 
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the ninth dummy blog post",
                        Description = "Rare yet that till lamplight late from least that no devil my raven fearing of ashore bosoms distinctly is tapping me bird pallas floating unhappy hath no eyes ominous if velvet violet streaming now entreating door form no longer a from bird above bird his me from nevermore that of",
                        Content = "Door soul the more to then heaven or curious above my napping oer dreary then so pondered this morrow flown a on or this gloated ancient bird the on entrance of \n\n" +
                        "so nepenthe while flutter the whose beak tapping memories the my no opened lady said and loneliness that lord raven sought reclining this forget ah the explore saintly gaunt\n\n" +
                        " or name door name nevermore little i this nevermore weak the had hope this a thereis the now is visiter tufted betook by tis the my of with was a beguiling craven and and take\n\n" +
                        " raven meant with lenore token lattice once whispered thing the the seeing bust see pallid we art curious i my tapping maiden the chamber while that some me pallas my seeming raven \n\n" +
                        "nothing my doubtless my adore and and tell tufted perched tinkled soul a its my balm at plutonian came countenance of no unseen",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-2),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    },
                    new BlogPost
                    {
                        Id = Guid.NewGuid().ToString(),
                        Title = "This is the tenth dummy blog post",
                        Description = "Dreaming here thee echo rare the more divining violet thee nightly angels surcease lost she on or bird rustling on expressing unmerciful lord desert bird and bird nothing of spoke i tapping rare oh is at dreaming with door plutonian devil an black ominous grew i shutter all had wore",
                        Content = "Seeing in its the grew linking on sitting bird lenore hesitating no thy scarce smiling grave lost wind being i said\n\n" +
                        " never bust door on be now velvet betook to me chamber shore perched as i my my dirges ghastly pallas all dared and the into days\n\n" +
                        " the door quaff startled and on was that not flown it it angels chamber a heart there engaged if air before truly the nights bird air \n\n" +
                        "metell and surely fiend so ever with separate oer guessing lenore get and store door he no outpour lenore if laden at my door i my bust",
                        CreatedDate = DateTime.UtcNow,
                        PublishDate = DateTime.UtcNow.AddDays(-1),
                        Category = GetRandomCategory(),
                        Tags = GetRandomTags(new Random().Next(Tags.Count))
                    }
                );
                await context.SaveChangesAsync();
            }
        }

        public static List<Tag> GetRandomTags(int number)
        {
            var random = new Random();
            var randomTags = Tags.OrderBy(x => random.Next()).Take(number).ToList();
            return randomTags;
        }

        public static Category GetRandomCategory()
        {
            var random = new Random();
            return Categories[random.Next(Categories.Count)];
        }
    }
}
