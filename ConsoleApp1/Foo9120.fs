namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9120 =
    | Foo of Foo9119
    | Bar

[<RequireQualifiedAccess>]
module Foo9120 =
    let foo: Foo9120 = Foo9120.Foo Foo9119.foo

    let tryGetFoo (foo: Foo9120) : Foo9119 option =
        match foo with
        | Foo9120.Foo foo -> Some foo
        | Foo9120.Bar -> None
