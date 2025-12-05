namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4612 =
    | Foo of Foo4611
    | Bar

[<RequireQualifiedAccess>]
module Foo4612 =
    let foo: Foo4612 = Foo4612.Foo Foo4611.foo

    let tryGetFoo (foo: Foo4612) : Foo4611 option =
        match foo with
        | Foo4612.Foo foo -> Some foo
        | Foo4612.Bar -> None
