namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1769 =
    | Foo of Foo1768
    | Bar

[<RequireQualifiedAccess>]
module Foo1769 =
    let foo: Foo1769 = Foo1769.Foo Foo1768.foo

    let tryGetFoo (foo: Foo1769) : Foo1768 option =
        match foo with
        | Foo1769.Foo foo -> Some foo
        | Foo1769.Bar -> None
