namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5133 =
    | Foo of Foo5132
    | Bar

[<RequireQualifiedAccess>]
module Foo5133 =
    let foo: Foo5133 = Foo5133.Foo Foo5132.foo

    let tryGetFoo (foo: Foo5133) : Foo5132 option =
        match foo with
        | Foo5133.Foo foo -> Some foo
        | Foo5133.Bar -> None
