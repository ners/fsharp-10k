namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo530 =
    | Foo of Foo529
    | Bar

[<RequireQualifiedAccess>]
module Foo530 =
    let foo: Foo530 = Foo530.Foo Foo529.foo

    let tryGetFoo (foo: Foo530) : Foo529 option =
        match foo with
        | Foo530.Foo foo -> Some foo
        | Foo530.Bar -> None
