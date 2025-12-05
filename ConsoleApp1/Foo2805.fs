namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2805 =
    | Foo of Foo2804
    | Bar

[<RequireQualifiedAccess>]
module Foo2805 =
    let foo: Foo2805 = Foo2805.Foo Foo2804.foo

    let tryGetFoo (foo: Foo2805) : Foo2804 option =
        match foo with
        | Foo2805.Foo foo -> Some foo
        | Foo2805.Bar -> None
