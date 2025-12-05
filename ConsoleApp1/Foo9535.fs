namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9535 =
    | Foo of Foo9534
    | Bar

[<RequireQualifiedAccess>]
module Foo9535 =
    let foo: Foo9535 = Foo9535.Foo Foo9534.foo

    let tryGetFoo (foo: Foo9535) : Foo9534 option =
        match foo with
        | Foo9535.Foo foo -> Some foo
        | Foo9535.Bar -> None
