import {AntiHookComponent} from '@react-carburetor/core';
import type {ReactNode} from 'react';

/** Properties of a section of the page. */
export interface ISectionFrameProps {
    id: string;
    title: string;
    lead: string;
    children: ReactNode;
}

/** A section of the page: an anchor, a heading, a lead paragraph and the content under them. */
export class SectionFrame extends AntiHookComponent<ISectionFrameProps> {
    /** The section. */
    public render(): ReactNode {
        return (
            <section id={this.props.id} className="section-block">
                <div className="section-inner">
                    <h2 className="section-title">{this.props.title}</h2>
                    <p className="section-lead">{this.props.lead}</p>
                    {this.props.children}
                </div>
            </section>
        );
    }
}
