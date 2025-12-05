namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo574 =
    | Foo of Foo573
    | Bar

[<RequireQualifiedAccess>]
module Foo574 =
    let foo: Foo574 = Foo574.Foo Foo573.foo

    let tryGetFoo (foo: Foo574) : Foo573 option =
        match foo with
        | Foo574.Foo foo -> Some foo
        | Foo574.Bar -> None
