namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2320 =
    | Foo of Foo2319
    | Bar

[<RequireQualifiedAccess>]
module Foo2320 =
    let foo: Foo2320 = Foo2320.Foo Foo2319.foo

    let tryGetFoo (foo: Foo2320) : Foo2319 option =
        match foo with
        | Foo2320.Foo foo -> Some foo
        | Foo2320.Bar -> None
