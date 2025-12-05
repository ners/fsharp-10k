namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2328 =
    | Foo of Foo2327
    | Bar

[<RequireQualifiedAccess>]
module Foo2328 =
    let foo: Foo2328 = Foo2328.Foo Foo2327.foo

    let tryGetFoo (foo: Foo2328) : Foo2327 option =
        match foo with
        | Foo2328.Foo foo -> Some foo
        | Foo2328.Bar -> None
