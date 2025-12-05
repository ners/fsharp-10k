namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9950 =
    | Foo of Foo9949
    | Bar

[<RequireQualifiedAccess>]
module Foo9950 =
    let foo: Foo9950 = Foo9950.Foo Foo9949.foo

    let tryGetFoo (foo: Foo9950) : Foo9949 option =
        match foo with
        | Foo9950.Foo foo -> Some foo
        | Foo9950.Bar -> None
