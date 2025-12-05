namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9540 =
    | Foo of Foo9539
    | Bar

[<RequireQualifiedAccess>]
module Foo9540 =
    let foo: Foo9540 = Foo9540.Foo Foo9539.foo

    let tryGetFoo (foo: Foo9540) : Foo9539 option =
        match foo with
        | Foo9540.Foo foo -> Some foo
        | Foo9540.Bar -> None
