namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5187 =
    | Foo of Foo5186
    | Bar

[<RequireQualifiedAccess>]
module Foo5187 =
    let foo: Foo5187 = Foo5187.Foo Foo5186.foo

    let tryGetFoo (foo: Foo5187) : Foo5186 option =
        match foo with
        | Foo5187.Foo foo -> Some foo
        | Foo5187.Bar -> None
