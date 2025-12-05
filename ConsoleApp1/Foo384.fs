namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo384 =
    | Foo of Foo383
    | Bar

[<RequireQualifiedAccess>]
module Foo384 =
    let foo: Foo384 = Foo384.Foo Foo383.foo

    let tryGetFoo (foo: Foo384) : Foo383 option =
        match foo with
        | Foo384.Foo foo -> Some foo
        | Foo384.Bar -> None
