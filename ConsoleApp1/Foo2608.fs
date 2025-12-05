namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2608 =
    | Foo of Foo2607
    | Bar

[<RequireQualifiedAccess>]
module Foo2608 =
    let foo: Foo2608 = Foo2608.Foo Foo2607.foo

    let tryGetFoo (foo: Foo2608) : Foo2607 option =
        match foo with
        | Foo2608.Foo foo -> Some foo
        | Foo2608.Bar -> None
