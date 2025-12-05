namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2059 =
    | Foo of Foo2058
    | Bar

[<RequireQualifiedAccess>]
module Foo2059 =
    let foo: Foo2059 = Foo2059.Foo Foo2058.foo

    let tryGetFoo (foo: Foo2059) : Foo2058 option =
        match foo with
        | Foo2059.Foo foo -> Some foo
        | Foo2059.Bar -> None
