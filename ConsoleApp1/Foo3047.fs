namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3047 =
    | Foo of Foo3046
    | Bar

[<RequireQualifiedAccess>]
module Foo3047 =
    let foo: Foo3047 = Foo3047.Foo Foo3046.foo

    let tryGetFoo (foo: Foo3047) : Foo3046 option =
        match foo with
        | Foo3047.Foo foo -> Some foo
        | Foo3047.Bar -> None
