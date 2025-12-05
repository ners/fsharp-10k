namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9050 =
    | Foo of Foo9049
    | Bar

[<RequireQualifiedAccess>]
module Foo9050 =
    let foo: Foo9050 = Foo9050.Foo Foo9049.foo

    let tryGetFoo (foo: Foo9050) : Foo9049 option =
        match foo with
        | Foo9050.Foo foo -> Some foo
        | Foo9050.Bar -> None
