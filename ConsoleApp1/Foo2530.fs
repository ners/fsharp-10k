namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2530 =
    | Foo of Foo2529
    | Bar

[<RequireQualifiedAccess>]
module Foo2530 =
    let foo: Foo2530 = Foo2530.Foo Foo2529.foo

    let tryGetFoo (foo: Foo2530) : Foo2529 option =
        match foo with
        | Foo2530.Foo foo -> Some foo
        | Foo2530.Bar -> None
