namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9811 =
    | Foo of Foo9810
    | Bar

[<RequireQualifiedAccess>]
module Foo9811 =
    let foo: Foo9811 = Foo9811.Foo Foo9810.foo

    let tryGetFoo (foo: Foo9811) : Foo9810 option =
        match foo with
        | Foo9811.Foo foo -> Some foo
        | Foo9811.Bar -> None
