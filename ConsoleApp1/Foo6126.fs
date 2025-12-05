namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6126 =
    | Foo of Foo6125
    | Bar

[<RequireQualifiedAccess>]
module Foo6126 =
    let foo: Foo6126 = Foo6126.Foo Foo6125.foo

    let tryGetFoo (foo: Foo6126) : Foo6125 option =
        match foo with
        | Foo6126.Foo foo -> Some foo
        | Foo6126.Bar -> None
