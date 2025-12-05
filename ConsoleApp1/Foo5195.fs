namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5195 =
    | Foo of Foo5194
    | Bar

[<RequireQualifiedAccess>]
module Foo5195 =
    let foo: Foo5195 = Foo5195.Foo Foo5194.foo

    let tryGetFoo (foo: Foo5195) : Foo5194 option =
        match foo with
        | Foo5195.Foo foo -> Some foo
        | Foo5195.Bar -> None
