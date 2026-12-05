const key = 'Language';

export function getPreferredLanguage() {
    return localStorage[key];
}

export function setPreferredLanguage(value) {
    localStorage[key] = value;
}
