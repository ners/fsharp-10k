namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2101 =
    | Foo of Foo2100
    | Bar

[<RequireQualifiedAccess>]
module Foo2101 =
    let foo: Foo2101 = Foo2101.Foo Foo2100.foo

    let tryGetFoo (foo: Foo2101) : Foo2100 option =
        match foo with
        | Foo2101.Foo foo -> Some foo
        | Foo2101.Bar -> None
