namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9629 =
    | Foo of Foo9628
    | Bar

[<RequireQualifiedAccess>]
module Foo9629 =
    let foo: Foo9629 = Foo9629.Foo Foo9628.foo

    let tryGetFoo (foo: Foo9629) : Foo9628 option =
        match foo with
        | Foo9629.Foo foo -> Some foo
        | Foo9629.Bar -> None
