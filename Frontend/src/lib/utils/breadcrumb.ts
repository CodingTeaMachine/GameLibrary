import { m } from '$lib/paraglide/messages'
import { Routes } from "../routes";


const breadcrumbLabels: Record<string, Breadcrumb> = {
    
    login: {
        label: m['page_titles.login'](),
        link: Routes.Login,
    },
    register: {
        label: m['page_titles.register'](),
        link: Routes.Register,
    },
    "forgot-password": {
        label: m['page_titles.forgot_password'](),
        link: Routes.ForgotPassword,
    },
    library: {
        label: m['page_titles.library'](),
        link: Routes.LibraryAll,
    },
    all: {
        label: m['page_titles.library_subpages.all'](),
        link: Routes.LibraryAll,
    },
    steam: {
        label: m['page_titles.library_subpages.steam'](),
        link: Routes.LibrarySteam,
    },
    support: {
        label: m['page_titles.support'](),
        link: Routes.Support,
    },
    feedback: {
        label: m['page_titles.feedback'](),
        link: Routes.Feedback,
    },
    "privacy-policy": {
        label: m['page_titles.privacy_policy'](),
        link: Routes.PrivacyPolicy,
    },
    "terms-of-service": {
        label: m['page_titles.terms_of_service'](),
        link: Routes.TermsOfService,
    },
    
    //Fallback
    home: {
        label: m['page_titles.home'](),
        link: Routes.Home,
    },
    unknown: {
        label: m['page_titles.unknown'](),
        link: Routes.Home
    }
}


export type Breadcrumb = {
    label: string,
    link: string,
}

export function getBreadcrumbParts(path: string): Breadcrumb[] {

    //Get each segment in the path, filtering out the empty parts like '//' or the last '/'
    const segments = path
        .split('/')
        .filter(Boolean);
    
    //If no segments are present, we are on the home page
    if(segments.length === 0) return [breadcrumbLabels.home];

    //Map segment parts to breadcrumb labels.
    //If a segment cannot me mapped, we return unknown
    return segments.map(segment => breadcrumbLabels[segment] ?? breadcrumbLabels.unknown);
}