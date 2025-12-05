namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2734 =
    | Foo of Foo2733
    | Bar

[<RequireQualifiedAccess>]
module Foo2734 =
    let foo: Foo2734 = Foo2734.Foo Foo2733.foo

    let tryGetFoo (foo: Foo2734) : Foo2733 option =
        match foo with
        | Foo2734.Foo foo -> Some foo
        | Foo2734.Bar -> None
