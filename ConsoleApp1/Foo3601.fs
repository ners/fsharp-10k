namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3601 =
    | Foo of Foo3600
    | Bar

[<RequireQualifiedAccess>]
module Foo3601 =
    let foo: Foo3601 = Foo3601.Foo Foo3600.foo

    let tryGetFoo (foo: Foo3601) : Foo3600 option =
        match foo with
        | Foo3601.Foo foo -> Some foo
        | Foo3601.Bar -> None
