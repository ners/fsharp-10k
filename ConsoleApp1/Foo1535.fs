namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1535 =
    | Foo of Foo1534
    | Bar

[<RequireQualifiedAccess>]
module Foo1535 =
    let foo: Foo1535 = Foo1535.Foo Foo1534.foo

    let tryGetFoo (foo: Foo1535) : Foo1534 option =
        match foo with
        | Foo1535.Foo foo -> Some foo
        | Foo1535.Bar -> None
