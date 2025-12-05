namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2247 =
    | Foo of Foo2246
    | Bar

[<RequireQualifiedAccess>]
module Foo2247 =
    let foo: Foo2247 = Foo2247.Foo Foo2246.foo

    let tryGetFoo (foo: Foo2247) : Foo2246 option =
        match foo with
        | Foo2247.Foo foo -> Some foo
        | Foo2247.Bar -> None
