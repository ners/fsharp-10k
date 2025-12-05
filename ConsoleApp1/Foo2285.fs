namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2285 =
    | Foo of Foo2284
    | Bar

[<RequireQualifiedAccess>]
module Foo2285 =
    let foo: Foo2285 = Foo2285.Foo Foo2284.foo

    let tryGetFoo (foo: Foo2285) : Foo2284 option =
        match foo with
        | Foo2285.Foo foo -> Some foo
        | Foo2285.Bar -> None
