namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1666 =
    | Foo of Foo1665
    | Bar

[<RequireQualifiedAccess>]
module Foo1666 =
    let foo: Foo1666 = Foo1666.Foo Foo1665.foo

    let tryGetFoo (foo: Foo1666) : Foo1665 option =
        match foo with
        | Foo1666.Foo foo -> Some foo
        | Foo1666.Bar -> None
