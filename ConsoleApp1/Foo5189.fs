namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5189 =
    | Foo of Foo5188
    | Bar

[<RequireQualifiedAccess>]
module Foo5189 =
    let foo: Foo5189 = Foo5189.Foo Foo5188.foo

    let tryGetFoo (foo: Foo5189) : Foo5188 option =
        match foo with
        | Foo5189.Foo foo -> Some foo
        | Foo5189.Bar -> None
