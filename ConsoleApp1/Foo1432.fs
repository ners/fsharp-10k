namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1432 =
    | Foo of Foo1431
    | Bar

[<RequireQualifiedAccess>]
module Foo1432 =
    let foo: Foo1432 = Foo1432.Foo Foo1431.foo

    let tryGetFoo (foo: Foo1432) : Foo1431 option =
        match foo with
        | Foo1432.Foo foo -> Some foo
        | Foo1432.Bar -> None
