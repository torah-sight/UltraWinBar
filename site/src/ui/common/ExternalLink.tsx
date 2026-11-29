import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** Properties of a link that leaves the site. */
export interface IExternalLinkProps {
    href: string;
    label: string;
    /** A card of the documents, or one of the two kinds of button. */
    kind: 'doc' | 'primary' | 'secondary';
}

/** A link to another site, opened in a new tab without handing it the page. */
export class ExternalLink extends AntiHookComponent<IExternalLinkProps> {
    /** The link, styled by its kind. */
    public render(): ReactNode {
        const {href, label, kind} = this.props;
        if (kind === 'primary') {
            return <a href={href} className="primary-link" rel="noopener noreferrer">{label}</a>;
        }
        if (kind === 'secondary') {
            return <a href={href} className="secondary-link" rel="noopener noreferrer">{label}</a>;
        }
        return <a href={href} className="doc-link" rel="noopener noreferrer">{label}</a>;
    }
}
