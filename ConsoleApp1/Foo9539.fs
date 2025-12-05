namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9539 =
    | Foo of Foo9538
    | Bar

[<RequireQualifiedAccess>]
module Foo9539 =
    let foo: Foo9539 = Foo9539.Foo Foo9538.foo

    let tryGetFoo (foo: Foo9539) : Foo9538 option =
        match foo with
        | Foo9539.Foo foo -> Some foo
        | Foo9539.Bar -> None
