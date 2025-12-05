namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1756 =
    | Foo of Foo1755
    | Bar

[<RequireQualifiedAccess>]
module Foo1756 =
    let foo: Foo1756 = Foo1756.Foo Foo1755.foo

    let tryGetFoo (foo: Foo1756) : Foo1755 option =
        match foo with
        | Foo1756.Foo foo -> Some foo
        | Foo1756.Bar -> None
