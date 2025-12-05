namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1388 =
    | Foo of Foo1387
    | Bar

[<RequireQualifiedAccess>]
module Foo1388 =
    let foo: Foo1388 = Foo1388.Foo Foo1387.foo

    let tryGetFoo (foo: Foo1388) : Foo1387 option =
        match foo with
        | Foo1388.Foo foo -> Some foo
        | Foo1388.Bar -> None
