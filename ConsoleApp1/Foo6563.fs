namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6563 =
    | Foo of Foo6562
    | Bar

[<RequireQualifiedAccess>]
module Foo6563 =
    let foo: Foo6563 = Foo6563.Foo Foo6562.foo

    let tryGetFoo (foo: Foo6563) : Foo6562 option =
        match foo with
        | Foo6563.Foo foo -> Some foo
        | Foo6563.Bar -> None
