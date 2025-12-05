namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1770 =
    | Foo of Foo1769
    | Bar

[<RequireQualifiedAccess>]
module Foo1770 =
    let foo: Foo1770 = Foo1770.Foo Foo1769.foo

    let tryGetFoo (foo: Foo1770) : Foo1769 option =
        match foo with
        | Foo1770.Foo foo -> Some foo
        | Foo1770.Bar -> None
