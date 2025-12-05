namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1434 =
    | Foo of Foo1433
    | Bar

[<RequireQualifiedAccess>]
module Foo1434 =
    let foo: Foo1434 = Foo1434.Foo Foo1433.foo

    let tryGetFoo (foo: Foo1434) : Foo1433 option =
        match foo with
        | Foo1434.Foo foo -> Some foo
        | Foo1434.Bar -> None
