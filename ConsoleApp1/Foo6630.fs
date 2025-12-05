namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6630 =
    | Foo of Foo6629
    | Bar

[<RequireQualifiedAccess>]
module Foo6630 =
    let foo: Foo6630 = Foo6630.Foo Foo6629.foo

    let tryGetFoo (foo: Foo6630) : Foo6629 option =
        match foo with
        | Foo6630.Foo foo -> Some foo
        | Foo6630.Bar -> None
