namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2245 =
    | Foo of Foo2244
    | Bar

[<RequireQualifiedAccess>]
module Foo2245 =
    let foo: Foo2245 = Foo2245.Foo Foo2244.foo

    let tryGetFoo (foo: Foo2245) : Foo2244 option =
        match foo with
        | Foo2245.Foo foo -> Some foo
        | Foo2245.Bar -> None
