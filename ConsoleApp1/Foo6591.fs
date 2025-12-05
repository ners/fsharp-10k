namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6591 =
    | Foo of Foo6590
    | Bar

[<RequireQualifiedAccess>]
module Foo6591 =
    let foo: Foo6591 = Foo6591.Foo Foo6590.foo

    let tryGetFoo (foo: Foo6591) : Foo6590 option =
        match foo with
        | Foo6591.Foo foo -> Some foo
        | Foo6591.Bar -> None
