namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9060 =
    | Foo of Foo9059
    | Bar

[<RequireQualifiedAccess>]
module Foo9060 =
    let foo: Foo9060 = Foo9060.Foo Foo9059.foo

    let tryGetFoo (foo: Foo9060) : Foo9059 option =
        match foo with
        | Foo9060.Foo foo -> Some foo
        | Foo9060.Bar -> None
