namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1356 =
    | Foo of Foo1355
    | Bar

[<RequireQualifiedAccess>]
module Foo1356 =
    let foo: Foo1356 = Foo1356.Foo Foo1355.foo

    let tryGetFoo (foo: Foo1356) : Foo1355 option =
        match foo with
        | Foo1356.Foo foo -> Some foo
        | Foo1356.Bar -> None
