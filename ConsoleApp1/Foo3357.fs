namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3357 =
    | Foo of Foo3356
    | Bar

[<RequireQualifiedAccess>]
module Foo3357 =
    let foo: Foo3357 = Foo3357.Foo Foo3356.foo

    let tryGetFoo (foo: Foo3357) : Foo3356 option =
        match foo with
        | Foo3357.Foo foo -> Some foo
        | Foo3357.Bar -> None
