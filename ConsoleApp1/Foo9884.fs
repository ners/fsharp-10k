namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9884 =
    | Foo of Foo9883
    | Bar

[<RequireQualifiedAccess>]
module Foo9884 =
    let foo: Foo9884 = Foo9884.Foo Foo9883.foo

    let tryGetFoo (foo: Foo9884) : Foo9883 option =
        match foo with
        | Foo9884.Foo foo -> Some foo
        | Foo9884.Bar -> None
