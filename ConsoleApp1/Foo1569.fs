namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1569 =
    | Foo of Foo1568
    | Bar

[<RequireQualifiedAccess>]
module Foo1569 =
    let foo: Foo1569 = Foo1569.Foo Foo1568.foo

    let tryGetFoo (foo: Foo1569) : Foo1568 option =
        match foo with
        | Foo1569.Foo foo -> Some foo
        | Foo1569.Bar -> None
