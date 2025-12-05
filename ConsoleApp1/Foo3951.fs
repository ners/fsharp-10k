namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3951 =
    | Foo of Foo3950
    | Bar

[<RequireQualifiedAccess>]
module Foo3951 =
    let foo: Foo3951 = Foo3951.Foo Foo3950.foo

    let tryGetFoo (foo: Foo3951) : Foo3950 option =
        match foo with
        | Foo3951.Foo foo -> Some foo
        | Foo3951.Bar -> None
