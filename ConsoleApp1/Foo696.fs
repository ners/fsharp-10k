namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo696 =
    | Foo of Foo695
    | Bar

[<RequireQualifiedAccess>]
module Foo696 =
    let foo: Foo696 = Foo696.Foo Foo695.foo

    let tryGetFoo (foo: Foo696) : Foo695 option =
        match foo with
        | Foo696.Foo foo -> Some foo
        | Foo696.Bar -> None
