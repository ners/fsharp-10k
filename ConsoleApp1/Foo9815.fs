namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9815 =
    | Foo of Foo9814
    | Bar

[<RequireQualifiedAccess>]
module Foo9815 =
    let foo: Foo9815 = Foo9815.Foo Foo9814.foo

    let tryGetFoo (foo: Foo9815) : Foo9814 option =
        match foo with
        | Foo9815.Foo foo -> Some foo
        | Foo9815.Bar -> None
