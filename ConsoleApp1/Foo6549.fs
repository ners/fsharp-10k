namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6549 =
    | Foo of Foo6548
    | Bar

[<RequireQualifiedAccess>]
module Foo6549 =
    let foo: Foo6549 = Foo6549.Foo Foo6548.foo

    let tryGetFoo (foo: Foo6549) : Foo6548 option =
        match foo with
        | Foo6549.Foo foo -> Some foo
        | Foo6549.Bar -> None
