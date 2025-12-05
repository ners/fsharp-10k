namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5188 =
    | Foo of Foo5187
    | Bar

[<RequireQualifiedAccess>]
module Foo5188 =
    let foo: Foo5188 = Foo5188.Foo Foo5187.foo

    let tryGetFoo (foo: Foo5188) : Foo5187 option =
        match foo with
        | Foo5188.Foo foo -> Some foo
        | Foo5188.Bar -> None
