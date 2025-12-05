namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9538 =
    | Foo of Foo9537
    | Bar

[<RequireQualifiedAccess>]
module Foo9538 =
    let foo: Foo9538 = Foo9538.Foo Foo9537.foo

    let tryGetFoo (foo: Foo9538) : Foo9537 option =
        match foo with
        | Foo9538.Foo foo -> Some foo
        | Foo9538.Bar -> None
