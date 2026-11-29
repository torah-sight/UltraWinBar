import {carburetorToken} from '@react-carburetor/core';
import {LightboxStore} from './LightboxStore.ts';

const createLightbox = (): LightboxStore => new LightboxStore();

/** The viewer store inside the scope of the page. */
export const lightboxToken = carburetorToken(createLightbox, 'ultrawinbar-site/lightbox');
