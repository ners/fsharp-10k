namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1382 =
    | Foo of Foo1381
    | Bar

[<RequireQualifiedAccess>]
module Foo1382 =
    let foo: Foo1382 = Foo1382.Foo Foo1381.foo

    let tryGetFoo (foo: Foo1382) : Foo1381 option =
        match foo with
        | Foo1382.Foo foo -> Some foo
        | Foo1382.Bar -> None
