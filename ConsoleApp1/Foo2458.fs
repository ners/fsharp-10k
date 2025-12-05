namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2458 =
    | Foo of Foo2457
    | Bar

[<RequireQualifiedAccess>]
module Foo2458 =
    let foo: Foo2458 = Foo2458.Foo Foo2457.foo

    let tryGetFoo (foo: Foo2458) : Foo2457 option =
        match foo with
        | Foo2458.Foo foo -> Some foo
        | Foo2458.Bar -> None
