// One place that decides how money is shown.
// The centre bills in Egyptian pounds; the old pages had "USD" hard-coded in four
// files, so a 700 EGP payment rendered as $700.
export const CURRENCY = "EGP";

const withCurrency = new Intl.NumberFormat("ar-EG-u-nu-latn", {
  style: "currency",
  currency: CURRENCY,
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

const plain = new Intl.NumberFormat("ar-EG-u-nu-latn", {
  minimumFractionDigits: 2,
  maximumFractionDigits: 2,
});

export function money(value) {
  return withCurrency.format(Number(value ?? 0));
}

export function moneyPlain(value) {
  return plain.format(Number(value ?? 0));
}

export const todayIso = () => new Date().toISOString().slice(0, 10);
