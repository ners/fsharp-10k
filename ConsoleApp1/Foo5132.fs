namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5132 =
    | Foo of Foo5131
    | Bar

[<RequireQualifiedAccess>]
module Foo5132 =
    let foo: Foo5132 = Foo5132.Foo Foo5131.foo

    let tryGetFoo (foo: Foo5132) : Foo5131 option =
        match foo with
        | Foo5132.Foo foo -> Some foo
        | Foo5132.Bar -> None
