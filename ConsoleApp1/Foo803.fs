namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo803 =
    | Foo of Foo802
    | Bar

[<RequireQualifiedAccess>]
module Foo803 =
    let foo: Foo803 = Foo803.Foo Foo802.foo

    let tryGetFoo (foo: Foo803) : Foo802 option =
        match foo with
        | Foo803.Foo foo -> Some foo
        | Foo803.Bar -> None
