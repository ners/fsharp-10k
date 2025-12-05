namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2176 =
    | Foo of Foo2175
    | Bar

[<RequireQualifiedAccess>]
module Foo2176 =
    let foo: Foo2176 = Foo2176.Foo Foo2175.foo

    let tryGetFoo (foo: Foo2176) : Foo2175 option =
        match foo with
        | Foo2176.Foo foo -> Some foo
        | Foo2176.Bar -> None
