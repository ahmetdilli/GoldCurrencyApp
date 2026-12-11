import { useQuery } from "@tanstack/react-query";
import { getMarketData } from "../api/marketApi";

// 30 sn de bir veri yenilemesi için yazıldı!

export const useMarket = () => {

    return useQuery({
        queryKey: ["market-overview"],
        queryFn: getMarketData,
        refetchInterval: 30000,
        staleTime: 20000
    });
};