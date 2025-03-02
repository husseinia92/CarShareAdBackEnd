<p style="font-size: 22px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hello {{model.advertiser}},</strong>
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	A new person shown interets with your advertisement ({{model.adname}}).
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666; margin-top: 20px; margin-bottom: 20px;">
	kindly check for more details at <a href="{{model.portal}}" target="_blank" style="color: #007BFF; text-decoration: none;">Advytech</a></li> portal.
</p>
<p>
		<table border="100%" cellpadding="0" cellspacing="0" style=" border-collapse: separate; vertical-align: top; mso-table-lspace: 0pt; mso-table-rspace: 0pt; width: 100%;">
				<tr style="text-align: center">
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Name</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.name}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Phone number</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.phone}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Email</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.email}}</p>
					</td>
					<td style="vertical-align: top;">
						<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Notes</p>
						<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.notes}}</p>
					</td>
				</tr>
		</table>	
</p>
<div>
<table border="0" width="100%" align="center" cellpadding="0" cellspacing="0">
       <tr style="display:none;"> 
           <td align="center">
                <img src="{{model.advylogo}}" alt="Logo" width="175" height="175">
           </td>
       </tr>
        <tr>
            <td align="center">
                &copy; {{model.currentyear}} Advytech
            </td>
       </tr>
</table>
</div>
