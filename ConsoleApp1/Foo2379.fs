namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2379 =
    | Foo of Foo2378
    | Bar

[<RequireQualifiedAccess>]
module Foo2379 =
    let foo: Foo2379 = Foo2379.Foo Foo2378.foo

    let tryGetFoo (foo: Foo2379) : Foo2378 option =
        match foo with
        | Foo2379.Foo foo -> Some foo
        | Foo2379.Bar -> None
