namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6611 =
    | Foo of Foo6610
    | Bar

[<RequireQualifiedAccess>]
module Foo6611 =
    let foo: Foo6611 = Foo6611.Foo Foo6610.foo

    let tryGetFoo (foo: Foo6611) : Foo6610 option =
        match foo with
        | Foo6611.Foo foo -> Some foo
        | Foo6611.Bar -> None
