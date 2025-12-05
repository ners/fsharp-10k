namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2311 =
    | Foo of Foo2310
    | Bar

[<RequireQualifiedAccess>]
module Foo2311 =
    let foo: Foo2311 = Foo2311.Foo Foo2310.foo

    let tryGetFoo (foo: Foo2311) : Foo2310 option =
        match foo with
        | Foo2311.Foo foo -> Some foo
        | Foo2311.Bar -> None
