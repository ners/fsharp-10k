namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9376 =
    | Foo of Foo9375
    | Bar

[<RequireQualifiedAccess>]
module Foo9376 =
    let foo: Foo9376 = Foo9376.Foo Foo9375.foo

    let tryGetFoo (foo: Foo9376) : Foo9375 option =
        match foo with
        | Foo9376.Foo foo -> Some foo
        | Foo9376.Bar -> None
