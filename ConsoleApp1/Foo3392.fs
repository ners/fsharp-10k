namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3392 =
    | Foo of Foo3391
    | Bar

[<RequireQualifiedAccess>]
module Foo3392 =
    let foo: Foo3392 = Foo3392.Foo Foo3391.foo

    let tryGetFoo (foo: Foo3392) : Foo3391 option =
        match foo with
        | Foo3392.Foo foo -> Some foo
        | Foo3392.Bar -> None
