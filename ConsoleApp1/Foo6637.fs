namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6637 =
    | Foo of Foo6636
    | Bar

[<RequireQualifiedAccess>]
module Foo6637 =
    let foo: Foo6637 = Foo6637.Foo Foo6636.foo

    let tryGetFoo (foo: Foo6637) : Foo6636 option =
        match foo with
        | Foo6637.Foo foo -> Some foo
        | Foo6637.Bar -> None
