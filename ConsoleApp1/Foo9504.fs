namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9504 =
    | Foo of Foo9503
    | Bar

[<RequireQualifiedAccess>]
module Foo9504 =
    let foo: Foo9504 = Foo9504.Foo Foo9503.foo

    let tryGetFoo (foo: Foo9504) : Foo9503 option =
        match foo with
        | Foo9504.Foo foo -> Some foo
        | Foo9504.Bar -> None
