namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3398 =
    | Foo of Foo3397
    | Bar

[<RequireQualifiedAccess>]
module Foo3398 =
    let foo: Foo3398 = Foo3398.Foo Foo3397.foo

    let tryGetFoo (foo: Foo3398) : Foo3397 option =
        match foo with
        | Foo3398.Foo foo -> Some foo
        | Foo3398.Bar -> None
