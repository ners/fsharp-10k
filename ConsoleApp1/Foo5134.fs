namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5134 =
    | Foo of Foo5133
    | Bar

[<RequireQualifiedAccess>]
module Foo5134 =
    let foo: Foo5134 = Foo5134.Foo Foo5133.foo

    let tryGetFoo (foo: Foo5134) : Foo5133 option =
        match foo with
        | Foo5134.Foo foo -> Some foo
        | Foo5134.Bar -> None
