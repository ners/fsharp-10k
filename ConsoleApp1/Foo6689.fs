namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6689 =
    | Foo of Foo6688
    | Bar

[<RequireQualifiedAccess>]
module Foo6689 =
    let foo: Foo6689 = Foo6689.Foo Foo6688.foo

    let tryGetFoo (foo: Foo6689) : Foo6688 option =
        match foo with
        | Foo6689.Foo foo -> Some foo
        | Foo6689.Bar -> None
