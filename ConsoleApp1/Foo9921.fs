namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9921 =
    | Foo of Foo9920
    | Bar

[<RequireQualifiedAccess>]
module Foo9921 =
    let foo: Foo9921 = Foo9921.Foo Foo9920.foo

    let tryGetFoo (foo: Foo9921) : Foo9920 option =
        match foo with
        | Foo9921.Foo foo -> Some foo
        | Foo9921.Bar -> None
