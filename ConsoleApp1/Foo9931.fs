namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9931 =
    | Foo of Foo9930
    | Bar

[<RequireQualifiedAccess>]
module Foo9931 =
    let foo: Foo9931 = Foo9931.Foo Foo9930.foo

    let tryGetFoo (foo: Foo9931) : Foo9930 option =
        match foo with
        | Foo9931.Foo foo -> Some foo
        | Foo9931.Bar -> None
