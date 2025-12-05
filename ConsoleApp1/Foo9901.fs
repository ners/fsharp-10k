namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9901 =
    | Foo of Foo9900
    | Bar

[<RequireQualifiedAccess>]
module Foo9901 =
    let foo: Foo9901 = Foo9901.Foo Foo9900.foo

    let tryGetFoo (foo: Foo9901) : Foo9900 option =
        match foo with
        | Foo9901.Foo foo -> Some foo
        | Foo9901.Bar -> None
