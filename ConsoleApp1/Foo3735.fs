namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3735 =
    | Foo of Foo3734
    | Bar

[<RequireQualifiedAccess>]
module Foo3735 =
    let foo: Foo3735 = Foo3735.Foo Foo3734.foo

    let tryGetFoo (foo: Foo3735) : Foo3734 option =
        match foo with
        | Foo3735.Foo foo -> Some foo
        | Foo3735.Bar -> None
