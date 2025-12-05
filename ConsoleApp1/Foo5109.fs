namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5109 =
    | Foo of Foo5108
    | Bar

[<RequireQualifiedAccess>]
module Foo5109 =
    let foo: Foo5109 = Foo5109.Foo Foo5108.foo

    let tryGetFoo (foo: Foo5109) : Foo5108 option =
        match foo with
        | Foo5109.Foo foo -> Some foo
        | Foo5109.Bar -> None
