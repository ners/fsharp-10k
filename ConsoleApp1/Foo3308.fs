namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3308 =
    | Foo of Foo3307
    | Bar

[<RequireQualifiedAccess>]
module Foo3308 =
    let foo: Foo3308 = Foo3308.Foo Foo3307.foo

    let tryGetFoo (foo: Foo3308) : Foo3307 option =
        match foo with
        | Foo3308.Foo foo -> Some foo
        | Foo3308.Bar -> None
