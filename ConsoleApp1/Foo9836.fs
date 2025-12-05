namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9836 =
    | Foo of Foo9835
    | Bar

[<RequireQualifiedAccess>]
module Foo9836 =
    let foo: Foo9836 = Foo9836.Foo Foo9835.foo

    let tryGetFoo (foo: Foo9836) : Foo9835 option =
        match foo with
        | Foo9836.Foo foo -> Some foo
        | Foo9836.Bar -> None
