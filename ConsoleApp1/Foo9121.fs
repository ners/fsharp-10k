namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9121 =
    | Foo of Foo9120
    | Bar

[<RequireQualifiedAccess>]
module Foo9121 =
    let foo: Foo9121 = Foo9121.Foo Foo9120.foo

    let tryGetFoo (foo: Foo9121) : Foo9120 option =
        match foo with
        | Foo9121.Foo foo -> Some foo
        | Foo9121.Bar -> None
