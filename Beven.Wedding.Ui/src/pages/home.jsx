import React, {useEffect} from "react";

import './home.css';
import InfoCard from "../components/infoCard.jsx";
import {useNavigate} from "react-router-dom";

import RingImage from "../assets/rings.png";

const Home = ({setCurrentPage, partyInfo, setLoginPopup}) =>
{
    setCurrentPage("home");
    const navigate = useNavigate();

    useEffect(() => {
        window.scrollTo({top: 0 ,behavior: "instant"});
    }, [])

    return (
        <div className="home">
            <div className="landing">
                <h1>Deven and Ben are Getting Married!</h1>
            </div>

            <div className="home-content">
                <InfoCard infoData={{ color : "var(--pure-white)", title : "Heck yeah we are!" , body : "This site is a hub with information on all of our wedding related festivities. Check back frequently for updates as we get closer to the big day!"}} />
                {partyInfo.defconLevel < 1 && <InfoCard mirrorWave={true} infoData={{ title: "Want details?", color : "var(--tan)"}} content={<button className={"info-button"} onClick={setLoginPopup(true)}>SIGN IN TO SEE MORE</button>}/>}
                {partyInfo.defconLevel > 0 && (
                    <InfoCard
                        mirrorWave={true}
                        infoData={{
                            color: "var(--tan)",
                            title: "Hi, " + partyInfo.safeDisplayName + "!",
                            body: "Explore our latest updates below.",
                        }}
                        content={
                            <>
                                <button className="page-button" onClick={() => navigate("/save-the-date")}>
                                    SAVE THE DATE
                                </button>
                                <button className="page-button" onClick={() => navigate("/engagement-party")}>
                                    ENGAGEMENT PARTY
                                </button>
                            </>
                        }
                    />
                )}
                <InfoCard infoData={{ textColor: "var(--tan)", color : "var(--light-green)", title : "Still have questions?"}} content={<button className={"empty-button"} style={{color: "var(--tan)"}} onClick={() => { navigate("/faq")}}>FREQUENTLY ASKED QUESTIONS</button>}/>
            </div>
        </div>
    )
}

export default Home;