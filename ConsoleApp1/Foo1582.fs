namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1582 =
    | Foo of Foo1581
    | Bar

[<RequireQualifiedAccess>]
module Foo1582 =
    let foo: Foo1582 = Foo1582.Foo Foo1581.foo

    let tryGetFoo (foo: Foo1582) : Foo1581 option =
        match foo with
        | Foo1582.Foo foo -> Some foo
        | Foo1582.Bar -> None
