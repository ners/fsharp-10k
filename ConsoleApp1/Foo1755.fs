namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1755 =
    | Foo of Foo1754
    | Bar

[<RequireQualifiedAccess>]
module Foo1755 =
    let foo: Foo1755 = Foo1755.Foo Foo1754.foo

    let tryGetFoo (foo: Foo1755) : Foo1754 option =
        match foo with
        | Foo1755.Foo foo -> Some foo
        | Foo1755.Bar -> None
