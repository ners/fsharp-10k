namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5771 =
    | Foo of Foo5770
    | Bar

[<RequireQualifiedAccess>]
module Foo5771 =
    let foo: Foo5771 = Foo5771.Foo Foo5770.foo

    let tryGetFoo (foo: Foo5771) : Foo5770 option =
        match foo with
        | Foo5771.Foo foo -> Some foo
        | Foo5771.Bar -> None
