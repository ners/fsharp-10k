namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo381 =
    | Foo of Foo380
    | Bar

[<RequireQualifiedAccess>]
module Foo381 =
    let foo: Foo381 = Foo381.Foo Foo380.foo

    let tryGetFoo (foo: Foo381) : Foo380 option =
        match foo with
        | Foo381.Foo foo -> Some foo
        | Foo381.Bar -> None
