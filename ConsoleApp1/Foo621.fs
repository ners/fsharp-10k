namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo621 =
    | Foo of Foo620
    | Bar

[<RequireQualifiedAccess>]
module Foo621 =
    let foo: Foo621 = Foo621.Foo Foo620.foo

    let tryGetFoo (foo: Foo621) : Foo620 option =
        match foo with
        | Foo621.Foo foo -> Some foo
        | Foo621.Bar -> None
