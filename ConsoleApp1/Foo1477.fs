namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1477 =
    | Foo of Foo1476
    | Bar

[<RequireQualifiedAccess>]
module Foo1477 =
    let foo: Foo1477 = Foo1477.Foo Foo1476.foo

    let tryGetFoo (foo: Foo1477) : Foo1476 option =
        match foo with
        | Foo1477.Foo foo -> Some foo
        | Foo1477.Bar -> None
