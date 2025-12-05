namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo124 =
    | Foo of Foo123
    | Bar

[<RequireQualifiedAccess>]
module Foo124 =
    let foo: Foo124 = Foo124.Foo Foo123.foo

    let tryGetFoo (foo: Foo124) : Foo123 option =
        match foo with
        | Foo124.Foo foo -> Some foo
        | Foo124.Bar -> None
