namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1381 =
    | Foo of Foo1380
    | Bar

[<RequireQualifiedAccess>]
module Foo1381 =
    let foo: Foo1381 = Foo1381.Foo Foo1380.foo

    let tryGetFoo (foo: Foo1381) : Foo1380 option =
        match foo with
        | Foo1381.Foo foo -> Some foo
        | Foo1381.Bar -> None
