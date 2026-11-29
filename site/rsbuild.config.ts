import {mkdir, readFile, writeFile} from 'node:fs/promises';
import {join} from 'node:path';
import tailwindcss from '@tailwindcss/postcss';
import {type RsbuildPlugin, defineConfig} from '@rsbuild/core';
import {pluginReact} from '@rsbuild/plugin-react';
import {LINKS} from '#src/content/links.ts';
import {LOCALES, type Locale} from '#src/i18n/locales.ts';
import {MESSAGES} from '#src/i18n/messages/messages.ts';
import {textDir} from '#src/i18n/textDir.ts';
import {LOGO_URI} from '#src/shell/logo.ts';

/** The site lives in the project folder of the organization's Pages: torah-sight.github.io/UltraWinBar/. */
const BASE = '/UltraWinBar/';

const escapeAttribute = (text: string): string => text.replaceAll('&', '&amp;').replaceAll('"', '&quot;');

const alternateLink = (locale: Locale): string =>
    `<link rel="alternate" hreflang="${locale}" href="${LINKS.site}${locale}/">`;

/** Links to the page of every language, so that a search engine offers each reader their own. */
const ALTERNATES = LOCALES.map(alternateLink).join('')
    + `<link rel="alternate" hreflang="x-default" href="${LINKS.site}">`;

/** What a visitor without scripts sees: the name, the lead and the way to the releases. */
const noscript = (locale: Locale): string => {
    const t = MESSAGES[locale].hero;
    return `<noscript><h1>UltraWinBar</h1><p>${t.title}</p><p>${t.lead}</p>`
        + `<p><a href="${LINKS.releases}">${t.download}</a></p></noscript>`;
};

/** The page of a language: the same page with its own lang, dir, title, description and plain-text fallback. */
const localize = (html: string, locale: Locale): string => {
    const t = MESSAGES[locale];
    return html
        .replace(/<html lang="[^"]*" dir="[^"]*">/, `<html lang="${locale}" dir="${textDir(locale)}">`)
        .replace(/<title>[^<]*<\/title>/, `<title>${t.siteTitle}</title>${ALTERNATES}`)
        .replace(/<meta name="description" content="[^"]*"\s*\/?>/,
            `<meta name="description" content="${escapeAttribute(t.siteDescription)}">`)
        .replace(/<noscript>[\s\S]*?<\/noscript>/, noscript(locale));
};

/** Writes the page of one language into its own folder. */
const writeLocalePage = async (dist: string, html: string, locale: Locale): Promise<void> => {
    await mkdir(join(dist, locale), {recursive: true});
    await writeFile(join(dist, locale, 'index.html'), localize(html, locale));
};

/** Writes the copies of index.html into en/, he/ and ru/. */
const writeLocalePages = async (dist: string): Promise<void> => {
    const html = await readFile(join(dist, 'index.html'), 'utf8');
    await Promise.all(LOCALES.map((locale) => writeLocalePage(dist, html, locale)));
};

/** The pages of the languages: addresses like /UltraWinBar/he/ open on GitHub Pages. */
const localePages: RsbuildPlugin = {
    name: 'ultrawinbar-site:locale-pages',
    setup: (api) => api.onAfterBuild(() => writeLocalePages(api.context.distPath))
};

export default defineConfig({
    plugins: [pluginReact(), localePages],
    source: {
        entry: {index: './src/main.tsx'},
        decorators: {version: '2023-11'}
    },
    html: {
        title: MESSAGES.en.siteTitle,
        template: './src/shell/index.html',
        templateParameters: {logoUri: LOGO_URI}
    },
    output: {
        assetPrefix: BASE,
        legalComments: 'none'
    },
    server: {base: BASE, historyApiFallback: true},
    tools: {
        postcss: (_options, {addPlugins}) => {
            addPlugins(tailwindcss());
        }
    }
});
