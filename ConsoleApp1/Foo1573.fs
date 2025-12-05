namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1573 =
    | Foo of Foo1572
    | Bar

[<RequireQualifiedAccess>]
module Foo1573 =
    let foo: Foo1573 = Foo1573.Foo Foo1572.foo

    let tryGetFoo (foo: Foo1573) : Foo1572 option =
        match foo with
        | Foo1573.Foo foo -> Some foo
        | Foo1573.Bar -> None
