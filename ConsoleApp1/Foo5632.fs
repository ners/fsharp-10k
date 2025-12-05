namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5632 =
    | Foo of Foo5631
    | Bar

[<RequireQualifiedAccess>]
module Foo5632 =
    let foo: Foo5632 = Foo5632.Foo Foo5631.foo

    let tryGetFoo (foo: Foo5632) : Foo5631 option =
        match foo with
        | Foo5632.Foo foo -> Some foo
        | Foo5632.Bar -> None
