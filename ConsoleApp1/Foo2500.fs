namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2500 =
    | Foo of Foo2499
    | Bar

[<RequireQualifiedAccess>]
module Foo2500 =
    let foo: Foo2500 = Foo2500.Foo Foo2499.foo

    let tryGetFoo (foo: Foo2500) : Foo2499 option =
        match foo with
        | Foo2500.Foo foo -> Some foo
        | Foo2500.Bar -> None
