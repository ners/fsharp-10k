namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5229 =
    | Foo of Foo5228
    | Bar

[<RequireQualifiedAccess>]
module Foo5229 =
    let foo: Foo5229 = Foo5229.Foo Foo5228.foo

    let tryGetFoo (foo: Foo5229) : Foo5228 option =
        match foo with
        | Foo5229.Foo foo -> Some foo
        | Foo5229.Bar -> None
