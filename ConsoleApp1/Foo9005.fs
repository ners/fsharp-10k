namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9005 =
    | Foo of Foo9004
    | Bar

[<RequireQualifiedAccess>]
module Foo9005 =
    let foo: Foo9005 = Foo9005.Foo Foo9004.foo

    let tryGetFoo (foo: Foo9005) : Foo9004 option =
        match foo with
        | Foo9005.Foo foo -> Some foo
        | Foo9005.Bar -> None
