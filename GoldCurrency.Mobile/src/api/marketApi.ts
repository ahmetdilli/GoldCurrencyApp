
import { api } from "./axiosClient";
import { MarketModel } from "../models/MarketModel";

export const getMarketData = async (): Promise<MarketModel> => {

    const response = await api.get<MarketModel>("/market/overview");

    return response.data;
};