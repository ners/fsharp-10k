namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2621 =
    | Foo of Foo2620
    | Bar

[<RequireQualifiedAccess>]
module Foo2621 =
    let foo: Foo2621 = Foo2621.Foo Foo2620.foo

    let tryGetFoo (foo: Foo2621) : Foo2620 option =
        match foo with
        | Foo2621.Foo foo -> Some foo
        | Foo2621.Bar -> None
