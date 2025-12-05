namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2573 =
    | Foo of Foo2572
    | Bar

[<RequireQualifiedAccess>]
module Foo2573 =
    let foo: Foo2573 = Foo2573.Foo Foo2572.foo

    let tryGetFoo (foo: Foo2573) : Foo2572 option =
        match foo with
        | Foo2573.Foo foo -> Some foo
        | Foo2573.Bar -> None
