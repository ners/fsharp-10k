namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2836 =
    | Foo of Foo2835
    | Bar

[<RequireQualifiedAccess>]
module Foo2836 =
    let foo: Foo2836 = Foo2836.Foo Foo2835.foo

    let tryGetFoo (foo: Foo2836) : Foo2835 option =
        match foo with
        | Foo2836.Foo foo -> Some foo
        | Foo2836.Bar -> None
