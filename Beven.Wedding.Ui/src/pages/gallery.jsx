import React, {useEffect, useState} from "react";

import './gallery.css';
import Wave from '../components/wave.jsx';
import ImageButton from "../components/imageButton.jsx";
import GalleryPopUp from "../components/galleryPopUp.jsx";

const Gallery = ({setCurrentPage}) =>
{
    setCurrentPage("gallery");
    const [showGalleryPopUp, setShowGalleryPopUp] = useState(false);
    const [imageIndex, setImageIndex] = useState(0);

    const modules = import.meta.glob('../assets/gallery/engagement/*.{jpg,jpeg,png,webp}', { eager: true });
    const engagementImages = Object.values(modules).map(module => module.default);

    const norco = import.meta.glob('../assets/gallery/norco/*.{jpg,jpeg,png,webp}', { eager: true });
    const norcoImages = Object.values(norco).map(module => module.default);

    const [imageGallery, setImageGallery] = useState(norcoImages);

    function SetImageIndex(index, maxIndex)
    {
        if (index < 0)
        {
            setImageIndex(0);
            return;
        }

        if(index > maxIndex-1)
        {
            index = maxIndex-1;
        }

        setImageIndex(index);
    }

    function openGalleryPopup(index, newGallery)
    {
        setImageGallery(newGallery);
        SetImageIndex(index, imageGallery.length);
        setShowGalleryPopUp(true);
    }

    useEffect(() => {
        window.scrollTo({top: 0 ,behavior: "instant"});
    }, [])

    return (
        <div className="gallery">
            <GalleryPopUp showPopup={showGalleryPopUp} closePopup={() => setShowGalleryPopUp(false)} image={imageGallery[imageIndex]}
                          currentIndex={imageIndex} maxIndex={imageGallery.length} arrowPrev={() => SetImageIndex(imageIndex-1, imageGallery.length)} arrowNext={() => SetImageIndex(imageIndex+1, imageGallery.length)} />
            <div className="gallery-top">
                <h1>Gallery</h1>
            </div>

            <div className="gallery-wall">
                <Wave isMirror={false}/>
                <h2>Where We Met</h2>
                <h3>Ben and Deven met at Norco College in 2014. They were once co-presidents of the Student Game Development Club.</h3>
                <h3>They both had a crush on each other at the time, but were too chicken to tell the other person. Look at them now!</h3>
                <div className="gallery-container">
                    {norcoImages.map((image, index) =>
                        (
                            <ImageButton onClick={() => openGalleryPopup(index, norcoImages)} image={image}/>
                        ))}
                </div>

                <h2>Our Engagement</h2>
                <h3>After Ben's original engagement plans had to be cancelled, they planned our engagement together in one evening. Inspired by Deven's ancient Pinterest board, Ben proposed in front of Deven's favorite ride at Disneyland.</h3>
                <h3> Fun fact: Deven did her own nails and photos were taken by a very sweet bystander!</h3>
                <div className="gallery-container">
                    {engagementImages.map((image, index) =>
                        (
                            <ImageButton onClick={() => openGalleryPopup(index, engagementImages)} image={image}/>
                        ))}
                </div>
            </div>
        </div>
    )
}

export default Gallery;