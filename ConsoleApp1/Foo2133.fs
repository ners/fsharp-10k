namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2133 =
    | Foo of Foo2132
    | Bar

[<RequireQualifiedAccess>]
module Foo2133 =
    let foo: Foo2133 = Foo2133.Foo Foo2132.foo

    let tryGetFoo (foo: Foo2133) : Foo2132 option =
        match foo with
        | Foo2133.Foo foo -> Some foo
        | Foo2133.Bar -> None
