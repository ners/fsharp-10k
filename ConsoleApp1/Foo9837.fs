namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9837 =
    | Foo of Foo9836
    | Bar

[<RequireQualifiedAccess>]
module Foo9837 =
    let foo: Foo9837 = Foo9837.Foo Foo9836.foo

    let tryGetFoo (foo: Foo9837) : Foo9836 option =
        match foo with
        | Foo9837.Foo foo -> Some foo
        | Foo9837.Bar -> None
