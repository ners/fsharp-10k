namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2837 =
    | Foo of Foo2836
    | Bar

[<RequireQualifiedAccess>]
module Foo2837 =
    let foo: Foo2837 = Foo2837.Foo Foo2836.foo

    let tryGetFoo (foo: Foo2837) : Foo2836 option =
        match foo with
        | Foo2837.Foo foo -> Some foo
        | Foo2837.Bar -> None
