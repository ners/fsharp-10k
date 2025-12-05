namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2240 =
    | Foo of Foo2239
    | Bar

[<RequireQualifiedAccess>]
module Foo2240 =
    let foo: Foo2240 = Foo2240.Foo Foo2239.foo

    let tryGetFoo (foo: Foo2240) : Foo2239 option =
        match foo with
        | Foo2240.Foo foo -> Some foo
        | Foo2240.Bar -> None
