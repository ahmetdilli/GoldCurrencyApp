
export interface PriceModel {
    code: string;
    name: string;
    unit: string;
    currency: string;
    buy: number;
    sell: number;
    change24h: number | null;
    time: string;
    fresh: boolean;
}
export interface MarketModel {
    updatedAt: string;
    checkedAt: string;
    marketStatus: string;
    sourceName: string;
    sourceUrl: string;
    gold: PriceModel[];
    currencies: PriceModel[];
}