namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9584 =
    | Foo of Foo9583
    | Bar

[<RequireQualifiedAccess>]
module Foo9584 =
    let foo: Foo9584 = Foo9584.Foo Foo9583.foo

    let tryGetFoo (foo: Foo9584) : Foo9583 option =
        match foo with
        | Foo9584.Foo foo -> Some foo
        | Foo9584.Bar -> None
