import React, {useEffect} from "react";
import './engagementParty.css';
import Wave from '../components/wave.jsx';
import Audio from "../components/audio.jsx";

const EngagementParty = ({setCurrentPage}) =>
{
    setCurrentPage("engagementParty");
    const openTab = url => {
        window.open(url, '_blank', 'noopener,noreferrer');
    };

    useEffect(() => {
        window.scrollTo({top: 0 ,behavior: "instant"});
    }, [])
    return (
        <div className="engagementParty">
            <Audio/>
            <div className="engagementParty-landing"/>

            <div className="engagementParty-intro">
                <Wave/>
                <div className="engagementParty-intro-left">
                    <h2>Join us for a neon-soaked night in Vice City to celebrate our engagement.</h2>
                </div>
                <div className="engagementParty-intro-right">
                    <h3>in association with</h3>
                    <div className="visit-leonida"/>
                </div>
            </div>

            <div className="engagementParty-faqContainer">
                <Wave isMirror={true}/>
                <div className="engagementParty-faqContainer-left">
                    <h2>WHEN</h2>
                    <p>March 20, 2027</p>
                    <p>5:00 PM</p>
                </div>
                <div className="engagementParty-faqContainer-right">
                    <h2>WHERE</h2>
                    <p>1164 Tolkien Road</p>
                    <p>Riverside, CA 92506</p>
                </div>
                <div className="engagementParty-faqContainer-left">
                    <h2>DRESS CODE</h2>
                    <p>Come wearing your favorite Leonida fashion statement. Interpret loosely, commit fully.</p>
                </div>
            </div>

            <div className="engagementParty-neverBeenContainer">
                <Wave/>
                <div className="engagementParty-neverBeenPanel">
                    <h2>NEW TO LEONIDA?</h2>
                    <h3>We got you covered. Check out the official Leonida state tourism page to learn about all the unique areas and characters that make the Goodtime State a place to remember.</h3>
                    <button className={"info-button"} onClick={() => openTab('https://www.rockstargames.com/VI/only-in-leonida')}>VISIT LEONIDA HOME</button>
                </div>
            </div>
        </div>
    )
}

export default EngagementParty;