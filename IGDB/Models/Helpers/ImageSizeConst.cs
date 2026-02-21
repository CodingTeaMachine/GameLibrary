namespace IGDB.Models.Helpers;

// These are from https://api-docs.igdb.com/#images

public class ImageSizeConst
{
	public static readonly ImageSize CoverSmall = new()
	{
		Name = "cover_small",
		Width = 90,
		Height = 128
	};
	
	
	public static readonly ImageSize CoverBig = new()
	{
		Name = "cover_big",
		Width = 264,
		Height = 374
	};
	
	public static readonly ImageSize ScreenshotMed = new()
	{
		Name = "screenshot_med",
		Width = 569,
		Height = 320
	};
	
	public static readonly ImageSize ScreenshotBig = new()
	{
		Name = "screenshot_big",
		Width = 889,
		Height = 500
	};
	
	public static readonly ImageSize ScreenshotHuge = new()
	{
		Name = "screenshot_huge",
		Width = 1280,
		Height = 720
	};

	public static readonly ImageSize LogoMed = new()
	{
		Name = "logo_med",
		Width = 284,
		Height = 160
	};
	
	public static readonly ImageSize Thumb = new()
	{
		Name = "thumb",
		Width = 90,
		Height = 90
	};
	
	public static readonly ImageSize Micro = new()
	{
		Name = "micro",
		Width = 35,
		Height = 35
	};
	
	public static readonly ImageSize _720p = new()
	{
		Name = "720p",
		Width = 1280,
		Height = 720
	};
	
	public static readonly ImageSize _1080p = new()
	{
		Name = "1080p",
		Width = 1920,
		Height = 1080
	};
}