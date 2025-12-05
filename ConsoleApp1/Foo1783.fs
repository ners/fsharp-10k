namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1783 =
    | Foo of Foo1782
    | Bar

[<RequireQualifiedAccess>]
module Foo1783 =
    let foo: Foo1783 = Foo1783.Foo Foo1782.foo

    let tryGetFoo (foo: Foo1783) : Foo1782 option =
        match foo with
        | Foo1783.Foo foo -> Some foo
        | Foo1783.Bar -> None
