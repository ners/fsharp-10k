namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9358 =
    | Foo of Foo9357
    | Bar

[<RequireQualifiedAccess>]
module Foo9358 =
    let foo: Foo9358 = Foo9358.Foo Foo9357.foo

    let tryGetFoo (foo: Foo9358) : Foo9357 option =
        match foo with
        | Foo9358.Foo foo -> Some foo
        | Foo9358.Bar -> None
