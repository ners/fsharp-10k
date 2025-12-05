namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2058 =
    | Foo of Foo2057
    | Bar

[<RequireQualifiedAccess>]
module Foo2058 =
    let foo: Foo2058 = Foo2058.Foo Foo2057.foo

    let tryGetFoo (foo: Foo2058) : Foo2057 option =
        match foo with
        | Foo2058.Foo foo -> Some foo
        | Foo2058.Bar -> None
