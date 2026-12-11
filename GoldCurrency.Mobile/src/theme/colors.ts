
export const lightColors = {
    background: "#F4F6FA",
    card: "#FFFFFF",
    text: "#172033",
    secondary: "#778196",
    border: "#E5E9F0",
    positive: "#159B65",
    negative: "#DC4242",
    accent: "#2878E5"
};

export const darkColors = {
    background: "#101827",
    card: "#1B2738",
    text: "#F3F6FC",
    secondary: "#9BA9BC",
    border: "#2B394C",
    positive: "#32D296",
    negative: "#FF6666",
    accent: "#63A4FF"
};

export type AppColors = {
  [K in keyof typeof darkColors]: string;
};
