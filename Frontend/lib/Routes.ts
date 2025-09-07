import { Breadcrumb } from "~/components/ui/breadcrumb";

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
	Library = "/library/all",
	LibraryAll = '/library/all',
	LibrarySteam = '/library/steam',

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
		link: Routes.LibraryAll,
	},
	all: {
		translationKey: "page_titles.library_subpages.all",
		link: Routes.LibraryAll,
	},
	steam: {
		translationKey: "page_titles.library_subpages.steam",
		link: Routes.LibrarySteam,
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

export type Breadcrumb = {
	translationKey: string,
	link: string,
}