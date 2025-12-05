namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1717 =
    | Foo of Foo1716
    | Bar

[<RequireQualifiedAccess>]
module Foo1717 =
    let foo: Foo1717 = Foo1717.Foo Foo1716.foo

    let tryGetFoo (foo: Foo1717) : Foo1716 option =
        match foo with
        | Foo1717.Foo foo -> Some foo
        | Foo1717.Bar -> None
