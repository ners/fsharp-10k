namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9487 =
    | Foo of Foo9486
    | Bar

[<RequireQualifiedAccess>]
module Foo9487 =
    let foo: Foo9487 = Foo9487.Foo Foo9486.foo

    let tryGetFoo (foo: Foo9487) : Foo9486 option =
        match foo with
        | Foo9487.Foo foo -> Some foo
        | Foo9487.Bar -> None
