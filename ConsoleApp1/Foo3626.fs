namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3626 =
    | Foo of Foo3625
    | Bar

[<RequireQualifiedAccess>]
module Foo3626 =
    let foo: Foo3626 = Foo3626.Foo Foo3625.foo

    let tryGetFoo (foo: Foo3626) : Foo3625 option =
        match foo with
        | Foo3626.Foo foo -> Some foo
        | Foo3626.Bar -> None
