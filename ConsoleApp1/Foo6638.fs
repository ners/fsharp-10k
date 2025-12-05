namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6638 =
    | Foo of Foo6637
    | Bar

[<RequireQualifiedAccess>]
module Foo6638 =
    let foo: Foo6638 = Foo6638.Foo Foo6637.foo

    let tryGetFoo (foo: Foo6638) : Foo6637 option =
        match foo with
        | Foo6638.Foo foo -> Some foo
        | Foo6638.Bar -> None
