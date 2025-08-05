import React, { useEffect, useRef, useState } from 'react';
import Chart from 'chart.js/auto'
import useAuth  from '../../hooks/useAuth';
import useAxiosPrivate from '../../hooks/useAxiosPrivate'; // KROK 1: Używamy naszego hooka





const Dashboard = () => {
    const earningsChartRef = useRef(null);
    const assetsChartRef = useRef(null);
    const earningsChartInstance = useRef(null);
    const assetsChartInstance = useRef(null);

    
    const [portfolio, setPortfolio] = useState(null);
    const [portfolioValues, setPortfolioValues] = useState([]);
    const [portfolioComponents, setPortfolioComponents] = useState([]);
    const [accountBalance, setAccountBalance] = useState(null);
    const [isLoading, setIsLoading] = useState(true); 
    const [error, setError] = useState('');

    const axiosPrivate = useAxiosPrivate(); 
    const { auth } = useAuth();

    
    useEffect(() => {
        const controller = new AbortController(); 

        const fetchDashboardData = async () => {
            setIsLoading(true);
            setError('');
            try {
                const portfolioResponse = await axiosPrivate.get('/Portfolio/my-portfolio', {
                    signal: controller.signal
                });
                const userPortfolio = portfolioResponse.data;
                setPortfolio(userPortfolio);

                if (userPortfolio) {
                    const [balanceRes, componentsRes, valuesRes] = await Promise.all([
                        axiosPrivate.get(`/AccountBalance/${userPortfolio.id}`, { signal: controller.signal }),
                        axiosPrivate.get(`/Portfolio/portfolio-components/${userPortfolio.id}`, { signal: controller.signal }),
                        axiosPrivate.get(`/Portfolio/portfolio-value/${userPortfolio.id}`, { signal: controller.signal })
                    ]);

                    setAccountBalance(balanceRes.data);
                    setPortfolioComponents(componentsRes.data);
                    setPortfolioValues(valuesRes.data);
                }
            } catch (err) {
                if (err.name !== 'CanceledError') {
                    console.error(err);
                    setError('Try to refresh page.');
                }
            } finally {
                setIsLoading(false);
            }
        };

        fetchDashboardData();

        return () => {
            controller.abort();
        };
    }, [axiosPrivate]);

   
    const createPortfolio = async () => {
        try {
            const response = await axiosPrivate.post("/Portfolio", { name: "My Portfolio" });
            setPortfolio(response.data);
        } catch (error) {
            console.error("Error creating portfolio:", error);
            setError("Nie udało się utworzyć portfolio.");
        }
    };
    
    useEffect(() => {
        if (portfolio) {
            if (earningsChartRef.current) {
                if (earningsChartInstance.current) earningsChartInstance.current.destroy();
                earningsChartInstance.current = new Chart(earningsChartRef.current, {
                    type: 'line',
                    data: {
                        labels: portfolioValues.map((pv) => `${pv.monthName} ${pv.year}`),
                        datasets: [
                            {
                                label: "Total Value",
                                data: portfolioValues.map((pv) => pv.totalValue),
                                backgroundColor: "rgba(78, 115, 223, 0.05)",
                                borderColor: "rgba(78, 115, 223, 1)",
                                fill: true,
                            },
                        ],
                    },
                    options: { maintainAspectRatio: false, plugins: { legend: { display: false } } }
                });
            }

            if (assetsChartRef.current) {
                if (assetsChartInstance.current) assetsChartInstance.current.destroy();
                const labels = Object.keys(portfolioComponents);
                const data = Object.values(portfolioComponents);
                assetsChartInstance.current = new Chart(assetsChartRef.current, {
                    type: 'doughnut',
                    data: {
                        labels: labels,
                        datasets: [{
                            data: data,
                            backgroundColor: ['#4e73df', '#1cc88a', '#36b9cc'],
                            borderColor: ['#ffffff', '#ffffff', '#ffffff']
                        }]
                    },
                    options: { maintainAspectRatio: false, plugins: { legend: { display: true, position: 'right' } } }
                });
            }
        }
    }, [portfolio, portfolioComponents, portfolioValues]);

    if (isLoading) {
        return <p>Ładowanie dashboardu...</p>;
    }

    if (error) {
        return <div className="alert alert-danger">{error}</div>;
    }

    return (
        <>
            <DashboardHeader />
            {!portfolio ? (
                <div className="text-center p-4">
                    <p>Nie znaleziono portfolio. Czy chcesz je utworzyć?</p>
                    <button className="btn btn-primary" onClick={createPortfolio}>Utwórz Portfolio</button>
                </div>
            ) : (
                <>
                    <EarningsCards accountBalance={accountBalance} />
                    <EarningsOverview chartRef={earningsChartRef} />
                    <AssetsOverview chartRef={assetsChartRef} />
                    <ProfitSection />
                </>
            )}
        </>
    );
};


const DashboardHeader = () => (
    <div className="d-sm-flex justify-content-between align-items-center mb-4">
        <h3 className="text-dark mb-0">Dashboard</h3>
    </div>
);

const EarningsCards = ({ accountBalance }) => (
    <div className="row">
        <div className="col-md-6 col-xl-3 mb-4">
            <div className="card shadow border-left-primary py-2">
                <div className="card-body">
                    <div className="text-dark fw-bold h5 mb-0"><span>${accountBalance !== null ? accountBalance.toFixed(2) : "Loading..."}</span></div>
                </div>
            </div>
        </div>
    </div>
);

const EarningsOverview = ({ chartRef }) => (
    <div className="col-12 mb-4">
        <div className="card shadow mb-4">
            <div className="card-header py-3">
                <h6 className="m-0 font-weight-bold text-primary">Earnings Overview</h6>
            </div>
            <div className="card-body">
                <div style={{ height: '300px' }}>
                    <canvas ref={chartRef}></canvas>
                </div>
            </div>
        </div>
    </div>
);

const AssetsOverview = ({ chartRef }) => (
    <div className="col-12 mb-4">
        <div className="card shadow mb-4">
            <div className="card-header py-3">
                <h6 className="m-0 font-weight-bold text-primary">Assets Overview</h6>
            </div>
            <div className="card-body">
                <div style={{ height: '300px' }}>
                    <canvas ref={chartRef}></canvas>
                </div>
            </div>
        </div>
    </div>
);

const ProfitSection = () => (
    <div className="row">
        <div className="col-12 mb-4">
            <div className="card shadow mb-4">
                <div className="card-body">
                    <h4 className="small fw-bold">Crypto<span className="float-end">60%</span></h4>
                    <div className="progress mb-4">
                        <div className="progress-bar bg-primary" role="progressbar" style={{ width: '60%' }}></div>
                    </div>
                </div>
            </div>
        </div>
    </div>
);

export default Dashboard;