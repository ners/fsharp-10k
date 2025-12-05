namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5342 =
    | Foo of Foo5341
    | Bar

[<RequireQualifiedAccess>]
module Foo5342 =
    let foo: Foo5342 = Foo5342.Foo Foo5341.foo

    let tryGetFoo (foo: Foo5342) : Foo5341 option =
        match foo with
        | Foo5342.Foo foo -> Some foo
        | Foo5342.Bar -> None
