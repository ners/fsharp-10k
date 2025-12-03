namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3625 = Foo of Foo3624 | Bar

[<RequireQualifiedAccess>]
module Foo3625 =
    let foo: Foo3625 = Foo3625.Foo Foo3624.foo
