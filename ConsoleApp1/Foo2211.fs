namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2211 =
    | Foo of Foo2210
    | Bar

[<RequireQualifiedAccess>]
module Foo2211 =
    let foo: Foo2211 = Foo2211.Foo Foo2210.foo

    let tryGetFoo (foo: Foo2211) : Foo2210 option =
        match foo with
        | Foo2211.Foo foo -> Some foo
        | Foo2211.Bar -> None
