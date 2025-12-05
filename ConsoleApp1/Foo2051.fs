namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2051 =
    | Foo of Foo2050
    | Bar

[<RequireQualifiedAccess>]
module Foo2051 =
    let foo: Foo2051 = Foo2051.Foo Foo2050.foo

    let tryGetFoo (foo: Foo2051) : Foo2050 option =
        match foo with
        | Foo2051.Foo foo -> Some foo
        | Foo2051.Bar -> None
