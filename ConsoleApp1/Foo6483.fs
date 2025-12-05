namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6483 =
    | Foo of Foo6482
    | Bar

[<RequireQualifiedAccess>]
module Foo6483 =
    let foo: Foo6483 = Foo6483.Foo Foo6482.foo

    let tryGetFoo (foo: Foo6483) : Foo6482 option =
        match foo with
        | Foo6483.Foo foo -> Some foo
        | Foo6483.Bar -> None
