namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5754 =
    | Foo of Foo5753
    | Bar

[<RequireQualifiedAccess>]
module Foo5754 =
    let foo: Foo5754 = Foo5754.Foo Foo5753.foo

    let tryGetFoo (foo: Foo5754) : Foo5753 option =
        match foo with
        | Foo5754.Foo foo -> Some foo
        | Foo5754.Bar -> None
