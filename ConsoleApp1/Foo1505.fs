namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1505 =
    | Foo of Foo1504
    | Bar

[<RequireQualifiedAccess>]
module Foo1505 =
    let foo: Foo1505 = Foo1505.Foo Foo1504.foo

    let tryGetFoo (foo: Foo1505) : Foo1504 option =
        match foo with
        | Foo1505.Foo foo -> Some foo
        | Foo1505.Bar -> None
