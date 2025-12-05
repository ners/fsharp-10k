namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2298 =
    | Foo of Foo2297
    | Bar

[<RequireQualifiedAccess>]
module Foo2298 =
    let foo: Foo2298 = Foo2298.Foo Foo2297.foo

    let tryGetFoo (foo: Foo2298) : Foo2297 option =
        match foo with
        | Foo2298.Foo foo -> Some foo
        | Foo2298.Bar -> None
