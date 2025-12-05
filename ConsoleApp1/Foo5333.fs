namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5333 =
    | Foo of Foo5332
    | Bar

[<RequireQualifiedAccess>]
module Foo5333 =
    let foo: Foo5333 = Foo5333.Foo Foo5332.foo

    let tryGetFoo (foo: Foo5333) : Foo5332 option =
        match foo with
        | Foo5333.Foo foo -> Some foo
        | Foo5333.Bar -> None
