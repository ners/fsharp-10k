namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1784 =
    | Foo of Foo1783
    | Bar

[<RequireQualifiedAccess>]
module Foo1784 =
    let foo: Foo1784 = Foo1784.Foo Foo1783.foo

    let tryGetFoo (foo: Foo1784) : Foo1783 option =
        match foo with
        | Foo1784.Foo foo -> Some foo
        | Foo1784.Bar -> None
