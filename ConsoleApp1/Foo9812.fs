namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9812 =
    | Foo of Foo9811
    | Bar

[<RequireQualifiedAccess>]
module Foo9812 =
    let foo: Foo9812 = Foo9812.Foo Foo9811.foo

    let tryGetFoo (foo: Foo9812) : Foo9811 option =
        match foo with
        | Foo9812.Foo foo -> Some foo
        | Foo9812.Bar -> None
