namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3284 =
    | Foo of Foo3283
    | Bar

[<RequireQualifiedAccess>]
module Foo3284 =
    let foo: Foo3284 = Foo3284.Foo Foo3283.foo

    let tryGetFoo (foo: Foo3284) : Foo3283 option =
        match foo with
        | Foo3284.Foo foo -> Some foo
        | Foo3284.Bar -> None
