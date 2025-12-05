namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3359 =
    | Foo of Foo3358
    | Bar

[<RequireQualifiedAccess>]
module Foo3359 =
    let foo: Foo3359 = Foo3359.Foo Foo3358.foo

    let tryGetFoo (foo: Foo3359) : Foo3358 option =
        match foo with
        | Foo3359.Foo foo -> Some foo
        | Foo3359.Bar -> None
