namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2378 =
    | Foo of Foo2377
    | Bar

[<RequireQualifiedAccess>]
module Foo2378 =
    let foo: Foo2378 = Foo2378.Foo Foo2377.foo

    let tryGetFoo (foo: Foo2378) : Foo2377 option =
        match foo with
        | Foo2378.Foo foo -> Some foo
        | Foo2378.Bar -> None
