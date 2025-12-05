namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9375 =
    | Foo of Foo9374
    | Bar

[<RequireQualifiedAccess>]
module Foo9375 =
    let foo: Foo9375 = Foo9375.Foo Foo9374.foo

    let tryGetFoo (foo: Foo9375) : Foo9374 option =
        match foo with
        | Foo9375.Foo foo -> Some foo
        | Foo9375.Bar -> None
