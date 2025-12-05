namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9006 =
    | Foo of Foo9005
    | Bar

[<RequireQualifiedAccess>]
module Foo9006 =
    let foo: Foo9006 = Foo9006.Foo Foo9005.foo

    let tryGetFoo (foo: Foo9006) : Foo9005 option =
        match foo with
        | Foo9006.Foo foo -> Some foo
        | Foo9006.Bar -> None
