<p style="font-size: 22px; font-family: Arial, sans-serif;  color: #00044a;">
	<strong>Hello {{model.name}},</strong>
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666;">
    Welcome to <strong>Advytech</strong>! We're thrilled to have you on board.
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666;">
	Get started by visiting our website: <a href="{{model.portal}}" target="_blank" style="color: #007BFF; text-decoration: none;">Advytech</a>
</p>
<p>
		<table border="100%" cellpadding="0" cellspacing="0" style=" border-collapse: separate; vertical-align: top; mso-table-lspace: 0pt; mso-table-rspace: 0pt; width: 100%;">
				<tr style="text-align: center">
				<td style="vertical-align: top;">
					<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">User Name</p>
					<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.email}}</p>
				</td>
				<td style="vertical-align: top;">
					<p style="font-size: 13px; font-family: Arial, sans-serif; color: #777777; margin: 0; margin-top: 30px;">Password</p>
					<p style="font-size: 21px; font-family: Arial, sans-serif; color: #444444; margin-bottom: 30px; margin-top: 6px;">{{model.password}}</p>
				</td>
				</tr>
		</table>	
</p>
<p style="font-size: 18px; font-family: Arial, sans-serif;  color: #666;">
	You may change your password at any time by following this link: <a href="{{model.changepassword}}" target="_blank" style="color: #007BFF; text-decoration: none;">Change Password</a>
</p>
<div>
<table border="0" width="100%" align="center" cellpadding="0" cellspacing="0">
       <tr style="display:none;"> 
           <td align="center">
                <img src="{{model.advylogo}}" alt="Logo" width="175" height="175">
           </td>
       </tr>
        <tr style="font-size: 15px; font-family: Arial, sans-serif;  color: #666;">
            <td align="center">
                &copy; {{model.currentyear}} Advytech
            </td>
       </tr>
</table>
</div>
