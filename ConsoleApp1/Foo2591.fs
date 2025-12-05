namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2591 =
    | Foo of Foo2590
    | Bar

[<RequireQualifiedAccess>]
module Foo2591 =
    let foo: Foo2591 = Foo2591.Foo Foo2590.foo

    let tryGetFoo (foo: Foo2591) : Foo2590 option =
        match foo with
        | Foo2591.Foo foo -> Some foo
        | Foo2591.Bar -> None
