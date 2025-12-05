namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2308 =
    | Foo of Foo2307
    | Bar

[<RequireQualifiedAccess>]
module Foo2308 =
    let foo: Foo2308 = Foo2308.Foo Foo2307.foo

    let tryGetFoo (foo: Foo2308) : Foo2307 option =
        match foo with
        | Foo2308.Foo foo -> Some foo
        | Foo2308.Bar -> None
