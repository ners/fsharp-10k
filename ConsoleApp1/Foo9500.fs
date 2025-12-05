namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9500 =
    | Foo of Foo9499
    | Bar

[<RequireQualifiedAccess>]
module Foo9500 =
    let foo: Foo9500 = Foo9500.Foo Foo9499.foo

    let tryGetFoo (foo: Foo9500) : Foo9499 option =
        match foo with
        | Foo9500.Foo foo -> Some foo
        | Foo9500.Bar -> None
