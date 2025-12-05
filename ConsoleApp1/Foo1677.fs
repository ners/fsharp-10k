namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1677 =
    | Foo of Foo1676
    | Bar

[<RequireQualifiedAccess>]
module Foo1677 =
    let foo: Foo1677 = Foo1677.Foo Foo1676.foo

    let tryGetFoo (foo: Foo1677) : Foo1676 option =
        match foo with
        | Foo1677.Foo foo -> Some foo
        | Foo1677.Bar -> None
