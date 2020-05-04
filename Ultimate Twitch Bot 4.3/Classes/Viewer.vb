Public Class Viewer

    Public Property Currency As Decimal = 0.00
    Public Property Holdings As Decimal = 0.00
    Public Property LiveTime As TimeSpan = New TimeSpan(0)
    Public Property OfflineTime As TimeSpan = New TimeSpan(0)
    Public Property HostingTime As TimeSpan = New TimeSpan(0)
    Public Property Donations As Decimal = 0
    Public Property Live As Boolean
    Public Property Online As Boolean
    Public Property GroupList As New List(Of String) 'Memory Only, do not save
    Public Property CommandPerms As New List(Of String) ' Memory Only, do not save
    Public Property CommandCooldowns As New Dictionary(Of String, Date)

    'API Data
    Public Property broadcaster_type As String
    Public Property description As String
    Public Property display_name As String = ""
    Public Property email As String
    Public Property login As String = ""
    Public Property offline_image_url As String
    Public Property profile_image_url As String
    Public Property logo As Bitmap
    Public Property type As String = ""
    Public Property view_count As Integer
    'Live API Data
    Public Property game_id As Integer
    Public Property game_name As String
    Public Property title As String
    Public Property viewer_count As Integer
    Public Property started_at As DateTime
    Public Property liveType As String


    'IRC Data
    Public Property badges As New Dictionary(Of String, Integer)
    Public Property _color As Color
    Public Property emotes As String
    Public Property _mod As Boolean = False
    Public Property room_id As Integer
    Public Property subscriber As Boolean = False
    Public Property tmi_sent_ts As String
    Public Property turbo As Boolean = False
    Public Property user_id As Integer = 0
    Public Property user_type As String
    Public Property oauth As String
    Public Property bits As Integer = 0
    Public Property admin As Boolean = False
    Public Property global_mod As Boolean = False
    Public Property staff As Boolean = False
    Public Property prime As Boolean = False
    Public Property vip As Boolean = False

    Public Property follower As Boolean = False
    Public Property followed_at As DateTime

    Public Property fakelogin As Boolean
    Public Property foundfrom As String



End Class
