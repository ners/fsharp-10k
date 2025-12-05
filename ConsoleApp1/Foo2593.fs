namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2593 =
    | Foo of Foo2592
    | Bar

[<RequireQualifiedAccess>]
module Foo2593 =
    let foo: Foo2593 = Foo2593.Foo Foo2592.foo

    let tryGetFoo (foo: Foo2593) : Foo2592 option =
        match foo with
        | Foo2593.Foo foo -> Some foo
        | Foo2593.Bar -> None
