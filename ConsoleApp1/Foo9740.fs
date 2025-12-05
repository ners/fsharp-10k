namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9740 =
    | Foo of Foo9739
    | Bar

[<RequireQualifiedAccess>]
module Foo9740 =
    let foo: Foo9740 = Foo9740.Foo Foo9739.foo

    let tryGetFoo (foo: Foo9740) : Foo9739 option =
        match foo with
        | Foo9740.Foo foo -> Some foo
        | Foo9740.Bar -> None
