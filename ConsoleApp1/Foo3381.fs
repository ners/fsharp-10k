namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3381 =
    | Foo of Foo3380
    | Bar

[<RequireQualifiedAccess>]
module Foo3381 =
    let foo: Foo3381 = Foo3381.Foo Foo3380.foo

    let tryGetFoo (foo: Foo3381) : Foo3380 option =
        match foo with
        | Foo3381.Foo foo -> Some foo
        | Foo3381.Bar -> None
