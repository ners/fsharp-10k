namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9105 =
    | Foo of Foo9104
    | Bar

[<RequireQualifiedAccess>]
module Foo9105 =
    let foo: Foo9105 = Foo9105.Foo Foo9104.foo

    let tryGetFoo (foo: Foo9105) : Foo9104 option =
        match foo with
        | Foo9105.Foo foo -> Some foo
        | Foo9105.Bar -> None
