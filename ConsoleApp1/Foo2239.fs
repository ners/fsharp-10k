namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2239 =
    | Foo of Foo2238
    | Bar

[<RequireQualifiedAccess>]
module Foo2239 =
    let foo: Foo2239 = Foo2239.Foo Foo2238.foo

    let tryGetFoo (foo: Foo2239) : Foo2238 option =
        match foo with
        | Foo2239.Foo foo -> Some foo
        | Foo2239.Bar -> None
