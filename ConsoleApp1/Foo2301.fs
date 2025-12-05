namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2301 =
    | Foo of Foo2300
    | Bar

[<RequireQualifiedAccess>]
module Foo2301 =
    let foo: Foo2301 = Foo2301.Foo Foo2300.foo

    let tryGetFoo (foo: Foo2301) : Foo2300 option =
        match foo with
        | Foo2301.Foo foo -> Some foo
        | Foo2301.Bar -> None
