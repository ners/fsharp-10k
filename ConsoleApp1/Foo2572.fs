namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2572 =
    | Foo of Foo2571
    | Bar

[<RequireQualifiedAccess>]
module Foo2572 =
    let foo: Foo2572 = Foo2572.Foo Foo2571.foo

    let tryGetFoo (foo: Foo2572) : Foo2571 option =
        match foo with
        | Foo2572.Foo foo -> Some foo
        | Foo2572.Bar -> None
