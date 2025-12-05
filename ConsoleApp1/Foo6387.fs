namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6387 =
    | Foo of Foo6386
    | Bar

[<RequireQualifiedAccess>]
module Foo6387 =
    let foo: Foo6387 = Foo6387.Foo Foo6386.foo

    let tryGetFoo (foo: Foo6387) : Foo6386 option =
        match foo with
        | Foo6387.Foo foo -> Some foo
        | Foo6387.Bar -> None
