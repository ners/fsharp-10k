namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6803 =
    | Foo of Foo6802
    | Bar

[<RequireQualifiedAccess>]
module Foo6803 =
    let foo: Foo6803 = Foo6803.Foo Foo6802.foo

    let tryGetFoo (foo: Foo6803) : Foo6802 option =
        match foo with
        | Foo6803.Foo foo -> Some foo
        | Foo6803.Bar -> None
