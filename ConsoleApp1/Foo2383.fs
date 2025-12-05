namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2383 =
    | Foo of Foo2382
    | Bar

[<RequireQualifiedAccess>]
module Foo2383 =
    let foo: Foo2383 = Foo2383.Foo Foo2382.foo

    let tryGetFoo (foo: Foo2383) : Foo2382 option =
        match foo with
        | Foo2383.Foo foo -> Some foo
        | Foo2383.Bar -> None
