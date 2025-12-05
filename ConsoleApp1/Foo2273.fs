namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2273 =
    | Foo of Foo2272
    | Bar

[<RequireQualifiedAccess>]
module Foo2273 =
    let foo: Foo2273 = Foo2273.Foo Foo2272.foo

    let tryGetFoo (foo: Foo2273) : Foo2272 option =
        match foo with
        | Foo2273.Foo foo -> Some foo
        | Foo2273.Bar -> None
