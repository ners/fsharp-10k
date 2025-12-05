namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2987 =
    | Foo of Foo2986
    | Bar

[<RequireQualifiedAccess>]
module Foo2987 =
    let foo: Foo2987 = Foo2987.Foo Foo2986.foo

    let tryGetFoo (foo: Foo2987) : Foo2986 option =
        match foo with
        | Foo2987.Foo foo -> Some foo
        | Foo2987.Bar -> None
