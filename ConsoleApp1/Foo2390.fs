namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2390 =
    | Foo of Foo2389
    | Bar

[<RequireQualifiedAccess>]
module Foo2390 =
    let foo: Foo2390 = Foo2390.Foo Foo2389.foo

    let tryGetFoo (foo: Foo2390) : Foo2389 option =
        match foo with
        | Foo2390.Foo foo -> Some foo
        | Foo2390.Bar -> None
