namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2243 =
    | Foo of Foo2242
    | Bar

[<RequireQualifiedAccess>]
module Foo2243 =
    let foo: Foo2243 = Foo2243.Foo Foo2242.foo

    let tryGetFoo (foo: Foo2243) : Foo2242 option =
        match foo with
        | Foo2243.Foo foo -> Some foo
        | Foo2243.Bar -> None
