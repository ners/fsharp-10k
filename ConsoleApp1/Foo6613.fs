namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6613 =
    | Foo of Foo6612
    | Bar

[<RequireQualifiedAccess>]
module Foo6613 =
    let foo: Foo6613 = Foo6613.Foo Foo6612.foo

    let tryGetFoo (foo: Foo6613) : Foo6612 option =
        match foo with
        | Foo6613.Foo foo -> Some foo
        | Foo6613.Bar -> None
