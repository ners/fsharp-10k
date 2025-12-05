namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2622 =
    | Foo of Foo2621
    | Bar

[<RequireQualifiedAccess>]
module Foo2622 =
    let foo: Foo2622 = Foo2622.Foo Foo2621.foo

    let tryGetFoo (foo: Foo2622) : Foo2621 option =
        match foo with
        | Foo2622.Foo foo -> Some foo
        | Foo2622.Bar -> None
