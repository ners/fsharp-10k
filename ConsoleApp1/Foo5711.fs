namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5711 =
    | Foo of Foo5710
    | Bar

[<RequireQualifiedAccess>]
module Foo5711 =
    let foo: Foo5711 = Foo5711.Foo Foo5710.foo

    let tryGetFoo (foo: Foo5711) : Foo5710 option =
        match foo with
        | Foo5711.Foo foo -> Some foo
        | Foo5711.Bar -> None
