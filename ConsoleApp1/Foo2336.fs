namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2336 =
    | Foo of Foo2335
    | Bar

[<RequireQualifiedAccess>]
module Foo2336 =
    let foo: Foo2336 = Foo2336.Foo Foo2335.foo

    let tryGetFoo (foo: Foo2336) : Foo2335 option =
        match foo with
        | Foo2336.Foo foo -> Some foo
        | Foo2336.Bar -> None
