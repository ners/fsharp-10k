namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5341 =
    | Foo of Foo5340
    | Bar

[<RequireQualifiedAccess>]
module Foo5341 =
    let foo: Foo5341 = Foo5341.Foo Foo5340.foo

    let tryGetFoo (foo: Foo5341) : Foo5340 option =
        match foo with
        | Foo5341.Foo foo -> Some foo
        | Foo5341.Bar -> None
