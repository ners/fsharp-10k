namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1294 =
    | Foo of Foo1293
    | Bar

[<RequireQualifiedAccess>]
module Foo1294 =
    let foo: Foo1294 = Foo1294.Foo Foo1293.foo

    let tryGetFoo (foo: Foo1294) : Foo1293 option =
        match foo with
        | Foo1294.Foo foo -> Some foo
        | Foo1294.Bar -> None
