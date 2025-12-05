namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1718 =
    | Foo of Foo1717
    | Bar

[<RequireQualifiedAccess>]
module Foo1718 =
    let foo: Foo1718 = Foo1718.Foo Foo1717.foo

    let tryGetFoo (foo: Foo1718) : Foo1717 option =
        match foo with
        | Foo1718.Foo foo -> Some foo
        | Foo1718.Bar -> None
