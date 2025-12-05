namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5800 =
    | Foo of Foo5799
    | Bar

[<RequireQualifiedAccess>]
module Foo5800 =
    let foo: Foo5800 = Foo5800.Foo Foo5799.foo

    let tryGetFoo (foo: Foo5800) : Foo5799 option =
        match foo with
        | Foo5800.Foo foo -> Some foo
        | Foo5800.Bar -> None
