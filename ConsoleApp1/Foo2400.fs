namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2400 =
    | Foo of Foo2399
    | Bar

[<RequireQualifiedAccess>]
module Foo2400 =
    let foo: Foo2400 = Foo2400.Foo Foo2399.foo

    let tryGetFoo (foo: Foo2400) : Foo2399 option =
        match foo with
        | Foo2400.Foo foo -> Some foo
        | Foo2400.Bar -> None
