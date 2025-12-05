namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5677 =
    | Foo of Foo5676
    | Bar

[<RequireQualifiedAccess>]
module Foo5677 =
    let foo: Foo5677 = Foo5677.Foo Foo5676.foo

    let tryGetFoo (foo: Foo5677) : Foo5676 option =
        match foo with
        | Foo5677.Foo foo -> Some foo
        | Foo5677.Bar -> None
