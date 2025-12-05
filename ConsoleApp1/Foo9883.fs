namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9883 =
    | Foo of Foo9882
    | Bar

[<RequireQualifiedAccess>]
module Foo9883 =
    let foo: Foo9883 = Foo9883.Foo Foo9882.foo

    let tryGetFoo (foo: Foo9883) : Foo9882 option =
        match foo with
        | Foo9883.Foo foo -> Some foo
        | Foo9883.Bar -> None
