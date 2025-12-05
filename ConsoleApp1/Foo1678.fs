namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1678 =
    | Foo of Foo1677
    | Bar

[<RequireQualifiedAccess>]
module Foo1678 =
    let foo: Foo1678 = Foo1678.Foo Foo1677.foo

    let tryGetFoo (foo: Foo1678) : Foo1677 option =
        match foo with
        | Foo1678.Foo foo -> Some foo
        | Foo1678.Bar -> None
