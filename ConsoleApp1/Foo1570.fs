namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1570 =
    | Foo of Foo1569
    | Bar

[<RequireQualifiedAccess>]
module Foo1570 =
    let foo: Foo1570 = Foo1570.Foo Foo1569.foo

    let tryGetFoo (foo: Foo1570) : Foo1569 option =
        match foo with
        | Foo1570.Foo foo -> Some foo
        | Foo1570.Bar -> None
