namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5765 =
    | Foo of Foo5764
    | Bar

[<RequireQualifiedAccess>]
module Foo5765 =
    let foo: Foo5765 = Foo5765.Foo Foo5764.foo

    let tryGetFoo (foo: Foo5765) : Foo5764 option =
        match foo with
        | Foo5765.Foo foo -> Some foo
        | Foo5765.Bar -> None
