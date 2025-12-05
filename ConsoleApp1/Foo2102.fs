namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2102 =
    | Foo of Foo2101
    | Bar

[<RequireQualifiedAccess>]
module Foo2102 =
    let foo: Foo2102 = Foo2102.Foo Foo2101.foo

    let tryGetFoo (foo: Foo2102) : Foo2101 option =
        match foo with
        | Foo2102.Foo foo -> Some foo
        | Foo2102.Bar -> None
