using PhotoGalleryApp.Services.Hashtags;

namespace PhotoGalleryApp.Tests.Services
{
    public class HashtagParserTests
    {
        [Fact]
        public void Parse_ReturnsEmptyList_WhenInputIsNull()
        {
            var result = HashtagParser.Parse(null);

            Assert.Empty(result);
        }

        [Fact]
        public void Parse_ReturnsEmptyList_WhenInputIsEmpty()
        {
            var result = HashtagParser.Parse("");

            Assert.Empty(result);
        }

        [Fact]
        public void Parse_RemovesHashSymbolAndTrimsSpaces()
        {
            var result = HashtagParser.Parse(" #Nature ,  #Travel ");

            Assert.Equal(new List<string> { "nature", "travel" }, result);
        }

        [Fact]
        public void Parse_ConvertsHashtagsToLowercase()
        {
            var result = HashtagParser.Parse("Nature,TRAVEL,SuMmEr");

            Assert.Equal(new List<string> { "nature", "travel", "summer" }, result);
        }

        [Fact]
        public void Parse_RemovesDuplicateHashtags()
        {
            var result = HashtagParser.Parse("nature, #nature, NATURE, travel");

            Assert.Equal(new List<string> { "nature", "travel" }, result);
        }
    }
}