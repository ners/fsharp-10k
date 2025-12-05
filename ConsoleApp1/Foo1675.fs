namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1675 =
    | Foo of Foo1674
    | Bar

[<RequireQualifiedAccess>]
module Foo1675 =
    let foo: Foo1675 = Foo1675.Foo Foo1674.foo

    let tryGetFoo (foo: Foo1675) : Foo1674 option =
        match foo with
        | Foo1675.Foo foo -> Some foo
        | Foo1675.Bar -> None
