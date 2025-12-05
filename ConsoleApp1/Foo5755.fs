namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5755 =
    | Foo of Foo5754
    | Bar

[<RequireQualifiedAccess>]
module Foo5755 =
    let foo: Foo5755 = Foo5755.Foo Foo5754.foo

    let tryGetFoo (foo: Foo5755) : Foo5754 option =
        match foo with
        | Foo5755.Foo foo -> Some foo
        | Foo5755.Bar -> None
