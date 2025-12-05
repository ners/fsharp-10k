namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1617 =
    | Foo of Foo1616
    | Bar

[<RequireQualifiedAccess>]
module Foo1617 =
    let foo: Foo1617 = Foo1617.Foo Foo1616.foo

    let tryGetFoo (foo: Foo1617) : Foo1616 option =
        match foo with
        | Foo1617.Foo foo -> Some foo
        | Foo1617.Bar -> None
