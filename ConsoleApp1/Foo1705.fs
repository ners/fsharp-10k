namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1705 =
    | Foo of Foo1704
    | Bar

[<RequireQualifiedAccess>]
module Foo1705 =
    let foo: Foo1705 = Foo1705.Foo Foo1704.foo

    let tryGetFoo (foo: Foo1705) : Foo1704 option =
        match foo with
        | Foo1705.Foo foo -> Some foo
        | Foo1705.Bar -> None
