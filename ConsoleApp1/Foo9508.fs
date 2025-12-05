namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9508 =
    | Foo of Foo9507
    | Bar

[<RequireQualifiedAccess>]
module Foo9508 =
    let foo: Foo9508 = Foo9508.Foo Foo9507.foo

    let tryGetFoo (foo: Foo9508) : Foo9507 option =
        match foo with
        | Foo9508.Foo foo -> Some foo
        | Foo9508.Bar -> None
