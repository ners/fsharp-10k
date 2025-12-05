namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6606 =
    | Foo of Foo6605
    | Bar

[<RequireQualifiedAccess>]
module Foo6606 =
    let foo: Foo6606 = Foo6606.Foo Foo6605.foo

    let tryGetFoo (foo: Foo6606) : Foo6605 option =
        match foo with
        | Foo6606.Foo foo -> Some foo
        | Foo6606.Bar -> None
