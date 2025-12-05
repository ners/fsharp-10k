namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1799 =
    | Foo of Foo1798
    | Bar

[<RequireQualifiedAccess>]
module Foo1799 =
    let foo: Foo1799 = Foo1799.Foo Foo1798.foo

    let tryGetFoo (foo: Foo1799) : Foo1798 option =
        match foo with
        | Foo1799.Foo foo -> Some foo
        | Foo1799.Bar -> None
