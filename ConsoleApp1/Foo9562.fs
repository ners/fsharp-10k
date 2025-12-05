namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9562 =
    | Foo of Foo9561
    | Bar

[<RequireQualifiedAccess>]
module Foo9562 =
    let foo: Foo9562 = Foo9562.Foo Foo9561.foo

    let tryGetFoo (foo: Foo9562) : Foo9561 option =
        match foo with
        | Foo9562.Foo foo -> Some foo
        | Foo9562.Bar -> None
