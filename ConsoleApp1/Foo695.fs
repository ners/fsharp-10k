namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo695 =
    | Foo of Foo694
    | Bar

[<RequireQualifiedAccess>]
module Foo695 =
    let foo: Foo695 = Foo695.Foo Foo694.foo

    let tryGetFoo (foo: Foo695) : Foo694 option =
        match foo with
        | Foo695.Foo foo -> Some foo
        | Foo695.Bar -> None
