namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo21 =
    | Foo of Foo20
    | Bar

[<RequireQualifiedAccess>]
module Foo21 =
    let foo: Foo21 = Foo21.Foo Foo20.foo

    let tryGetFoo (foo: Foo21) : Foo20 option =
        match foo with
        | Foo21.Foo foo -> Some foo
        | Foo21.Bar -> None
