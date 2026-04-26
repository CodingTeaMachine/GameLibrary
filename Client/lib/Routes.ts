export enum Routes {
	//General
	Home = '/',

	//Authentication
	Login = '/login',
	Register = '/register',
	ForgotPassword = '/forgot-password',
	Logout = '/logout',
	Account = '/account',

	//Library
	Library = "/library",
	Game = "/game/:id",

	//Extra
	Support = '/support',
	Feedback = '/feedback',
	PrivacyPolicy = '/privacy-policy',
	TermsOfService = '/terms-of-service',
}

export const RouteNames = Object.freeze({
	login: {
		translationKey: "page_titles.login",
		link: Routes.Login,
	},
	register: {
		translationKey: "page_titles.register",
		link: Routes.Register,
	},
	"forgot-password": {
		translationKey: "page_titles.forgot_password",
		link: Routes.ForgotPassword,
	},
	library: {
		translationKey: "page_titles.library",
		link: Routes.Library,
	},
	"view-game": {
		translationKey: "page_titles.view_game",
		link: Routes.Game,
	},
	support: {
		translationKey: "page_titles.support",
		link: Routes.Support,
	},
	feedback: {
		translationKey: "page_titles.feedback",
		link: Routes.Feedback,
	},
	"privacy-policy": {
		translationKey: "page_titles.privacy_policy",
		link: Routes.PrivacyPolicy,
	},
	"terms-of-service": {
		translationKey: "page_titles.terms_of_service",
		link: Routes.TermsOfService,
	},
	account: {
		translationKey: "page_titles.account",
		link: Routes.Account,
	},

	//Fallback
	home: {
		translationKey: "page_titles.home",
		link: Routes.Home,
	},
	unknown: {
		translationKey: "page_titles.unknown",
		link: Routes.Home
	}
});

