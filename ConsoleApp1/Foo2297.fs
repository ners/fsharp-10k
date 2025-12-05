namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2297 =
    | Foo of Foo2296
    | Bar

[<RequireQualifiedAccess>]
module Foo2297 =
    let foo: Foo2297 = Foo2297.Foo Foo2296.foo

    let tryGetFoo (foo: Foo2297) : Foo2296 option =
        match foo with
        | Foo2297.Foo foo -> Some foo
        | Foo2297.Bar -> None
