namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3206 =
    | Foo of Foo3205
    | Bar

[<RequireQualifiedAccess>]
module Foo3206 =
    let foo: Foo3206 = Foo3206.Foo Foo3205.foo

    let tryGetFoo (foo: Foo3206) : Foo3205 option =
        match foo with
        | Foo3206.Foo foo -> Some foo
        | Foo3206.Bar -> None
