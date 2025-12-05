namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1274 =
    | Foo of Foo1273
    | Bar

[<RequireQualifiedAccess>]
module Foo1274 =
    let foo: Foo1274 = Foo1274.Foo Foo1273.foo

    let tryGetFoo (foo: Foo1274) : Foo1273 option =
        match foo with
        | Foo1274.Foo foo -> Some foo
        | Foo1274.Bar -> None
