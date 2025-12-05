namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2132 =
    | Foo of Foo2131
    | Bar

[<RequireQualifiedAccess>]
module Foo2132 =
    let foo: Foo2132 = Foo2132.Foo Foo2131.foo

    let tryGetFoo (foo: Foo2132) : Foo2131 option =
        match foo with
        | Foo2132.Foo foo -> Some foo
        | Foo2132.Bar -> None
