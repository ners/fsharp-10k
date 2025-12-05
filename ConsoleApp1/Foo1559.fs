namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1559 =
    | Foo of Foo1558
    | Bar

[<RequireQualifiedAccess>]
module Foo1559 =
    let foo: Foo1559 = Foo1559.Foo Foo1558.foo

    let tryGetFoo (foo: Foo1559) : Foo1558 option =
        match foo with
        | Foo1559.Foo foo -> Some foo
        | Foo1559.Bar -> None
