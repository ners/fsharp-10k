namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6564 =
    | Foo of Foo6563
    | Bar

[<RequireQualifiedAccess>]
module Foo6564 =
    let foo: Foo6564 = Foo6564.Foo Foo6563.foo

    let tryGetFoo (foo: Foo6564) : Foo6563 option =
        match foo with
        | Foo6564.Foo foo -> Some foo
        | Foo6564.Bar -> None
