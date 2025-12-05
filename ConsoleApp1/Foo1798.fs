namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1798 =
    | Foo of Foo1797
    | Bar

[<RequireQualifiedAccess>]
module Foo1798 =
    let foo: Foo1798 = Foo1798.Foo Foo1797.foo

    let tryGetFoo (foo: Foo1798) : Foo1797 option =
        match foo with
        | Foo1798.Foo foo -> Some foo
        | Foo1798.Bar -> None
