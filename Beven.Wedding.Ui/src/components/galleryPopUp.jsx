import "./galleryPopUp.css";
import ImageButton from "./imageButton.jsx";
import React from "react";

import CloseButton from "../assets/CloseButton.png";
import ArrowLeft from "../assets/Arrow-left.png";
import ArrowRight from "../assets/Arrow-right.png";


const GalleryPopUp = ({showPopup, closePopup, image, currentIndex, maxIndex, arrowPrev, arrowNext}) =>
{
    if(!showPopup) {return null}
    return (
        <div className="galleryPopUp">
            <button className="closeButton" onClick={closePopup}/>
            <div className="imageContainer">
                <div className={"closeGallery"}><ImageButton image={CloseButton} onClick={closePopup}/></div>
                <img className="gallery-image" src={image} alt="image not found"/>
                <div className={"navContainer"}>
                    <div className="arrow-left"><ImageButton image={ArrowLeft} onClick={arrowPrev}/></div>
                    <h2>{currentIndex+1}/{maxIndex}</h2>
                    <div className="arrow-right"><ImageButton image={ArrowRight} onClick={arrowNext}/></div>
                </div>
            </div>
        </div>
    )
}

export default GalleryPopUp;