namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5167 =
    | Foo of Foo5166
    | Bar

[<RequireQualifiedAccess>]
module Foo5167 =
    let foo: Foo5167 = Foo5167.Foo Foo5166.foo

    let tryGetFoo (foo: Foo5167) : Foo5166 option =
        match foo with
        | Foo5167.Foo foo -> Some foo
        | Foo5167.Bar -> None
