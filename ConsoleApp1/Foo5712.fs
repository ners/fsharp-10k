namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5712 =
    | Foo of Foo5711
    | Bar

[<RequireQualifiedAccess>]
module Foo5712 =
    let foo: Foo5712 = Foo5712.Foo Foo5711.foo

    let tryGetFoo (foo: Foo5712) : Foo5711 option =
        match foo with
        | Foo5712.Foo foo -> Some foo
        | Foo5712.Bar -> None
