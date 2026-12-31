import React from "react";

import './footer.css';
import Wave from './wave.jsx';

const Footer = ({isEP}) =>
{
    const d = new Date();
    let year = d.getFullYear();
    let yearLink = "https://getfullyear.com"

    let footerClassName = "footer";
    let footerContentClassName = "footer-content";
    if(isEP)
    {
        footerClassName = " footer-alt";
        footerContentClassName = "footer-content-alt";
    }

    return (
        <div className={footerClassName}>
            <Wave isMirror={true} height={45}/>
            <div className={footerContentClassName}>
                <p>
                    Made with ❤ by Ben & Deven
                    <br/>
                    © <a href={yearLink}>{year}</a>
                </p>
            </div>
        </div>
    )
}

export default Footer;