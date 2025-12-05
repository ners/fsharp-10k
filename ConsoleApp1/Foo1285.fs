namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1285 =
    | Foo of Foo1284
    | Bar

[<RequireQualifiedAccess>]
module Foo1285 =
    let foo: Foo1285 = Foo1285.Foo Foo1284.foo

    let tryGetFoo (foo: Foo1285) : Foo1284 option =
        match foo with
        | Foo1285.Foo foo -> Some foo
        | Foo1285.Bar -> None
