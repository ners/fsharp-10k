namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9581 =
    | Foo of Foo9580
    | Bar

[<RequireQualifiedAccess>]
module Foo9581 =
    let foo: Foo9581 = Foo9581.Foo Foo9580.foo

    let tryGetFoo (foo: Foo9581) : Foo9580 option =
        match foo with
        | Foo9581.Foo foo -> Some foo
        | Foo9581.Bar -> None
