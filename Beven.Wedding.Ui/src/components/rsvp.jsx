import { useState } from "react";
import "./rsvp.css";

const RSVP_ENDPOINT = "https://beven-wedding-fx-fsghcmcrgse2deby.westus2-01.azurewebsites.net/api/rsvp";
const UNKNOWN_EVENT = "Unknown";

const Rsvp = (
    {
        partyMembers,
        weddingEvent=UNKNOWN_EVENT,
        allowPlusOnes = true,
        pressedBgColor = "",
        pressedTextColor = "",
        pressedBorderColor = "",
    }) =>
{
    const getPressedStyle = (isPressed, { bgColor, textColor, borderColor }) => {
        if (!isPressed) return undefined;

        const style = {};
        if (bgColor) style.backgroundColor = bgColor;
        if (textColor) style.color = textColor;
        if (borderColor) style.borderColor = borderColor;

        return Object.keys(style).length > 0 ? style : undefined;
    };

    const members = Array.isArray(partyMembers) ? partyMembers : [];

    const [responses, setResponses] = useState(() => members.map(() => null));
    const [plusOneCount, setPlusOneCount] = useState(0);
    const [status, setStatus] = useState("idle");

    const setAttendance = (index, attending) =>
    {
        setResponses((prev) => prev.map((val, i) => (i === index ? attending : val)));
        if (status !== "idle") setStatus("idle");
    };

    const handleSubmit = async (e) =>
    {
        e.preventDefault();

        if (members.length === 0)
            return;

        setStatus("submitting");

        const normalizedPlusOneCount = Math.max(0, Number(plusOneCount) || 0);

        const payload = members.map((person, index) => ({
            FirstName: person.FirstName,
            GroupAlias: person.GroupAlias,
            WeddingEvent: weddingEvent,
            PlusOneCount: normalizedPlusOneCount,
            AttendingEvent: responses[index] ?? false,
        }));

        try
        {
            console.log(JSON.stringify({ Responses: payload }));
            const response = await fetch(RSVP_ENDPOINT,
                {
                    method: "POST",
                    headers: { "Content-Type": "application/json", accept: "application/json" },
                    body: JSON.stringify({ Responses: payload }),
                });

            const rawText = await response.text();
            const data = rawText ? JSON.parse(rawText) : null;

            if (!response.ok)
            {
                console.log("API error:", response.status, data ?? rawText);
                console.log("Error fetching data: " + e);
                throw new Error(`RSVP request failed with ${response.statusText}`);
            }

            setStatus("saved");
        }
        catch (e)
        {
            console.error("Failed to submit RSVP:", e);
            setStatus("error");
        }
    };

    if (members.length === 0)
    {
        return <p className="rsvp-empty">No party details available.</p>;
    }

    const pressedColors = {
        bgColor: pressedBgColor,
        textColor: pressedTextColor,
        borderColor: pressedBorderColor,
    };

    return (
        <form className="rsvp-form" onSubmit={handleSubmit}>
            <h2>RSVP</h2>
            {members.map((person, index) => {
                const choice = responses[index];

                return (
                    <div className="rsvp-guest" key={index}>
                        <p className="rsvp-guest-name">
                            {person.FirstName} {person.LastName}
                        </p>
                        <div className="rsvp-toggle-group" role="group" aria-label={`RSVP for ${person.FirstName} ${person.LastName}`}>

                            <button
                                type="button"
                                className="rsvp-toggle-btn"
                                aria-pressed={choice === true}
                                style={getPressedStyle(choice === true, pressedColors)}
                                onClick={() => setAttendance(index, true)}
                            >
                                I'LL BE THERE
                            </button>
                            <button
                                type="button"
                                className="rsvp-toggle-btn"
                                aria-pressed={choice === false}
                                style={getPressedStyle(choice === false, pressedColors)}
                                onClick={() => setAttendance(index, false)}
                            >
                                CAN'T MAKE IT
                            </button>
                        </div>
                    </div>
                );
            })}

            {allowPlusOnes && (
                <div className="rsvp-plus-one">
                    <label className="rsvp-label" htmlFor={`plus-one-${weddingEvent}`}>
                        <p>BRINGING ANY PLUS ONES?</p>
                    </label>
                    <input
                        id={`plus-one-${weddingEvent}`}
                        className="rsvp-input"
                        type="number"
                        min="0"
                        step="1"
                        value={plusOneCount}
                        onChange={(e) => setPlusOneCount(e.target.value)}
                    />
                </div>
            )}

            <button
                type="submit"
                className="rsvp-submit-btn"
                disabled={status === "submitting"}
            >
                {status === "submitting" ? "SENDING..." : "SEND RSVP"}
            </button>

            {status === "saved" && <p className="rsvp-status">We got your RSVP! Check your email for your confirmation.</p>}
            {status === "error" && (
                <p className="rsvp-status">Couldn't send your RSVP! Please try again.</p>
            )}
        </form>
    );
};

export default Rsvp;