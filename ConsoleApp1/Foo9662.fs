namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9662 =
    | Foo of Foo9661
    | Bar

[<RequireQualifiedAccess>]
module Foo9662 =
    let foo: Foo9662 = Foo9662.Foo Foo9661.foo

    let tryGetFoo (foo: Foo9662) : Foo9661 option =
        match foo with
        | Foo9662.Foo foo -> Some foo
        | Foo9662.Bar -> None
