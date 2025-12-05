namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6300 =
    | Foo of Foo6299
    | Bar

[<RequireQualifiedAccess>]
module Foo6300 =
    let foo: Foo6300 = Foo6300.Foo Foo6299.foo

    let tryGetFoo (foo: Foo6300) : Foo6299 option =
        match foo with
        | Foo6300.Foo foo -> Some foo
        | Foo6300.Bar -> None
