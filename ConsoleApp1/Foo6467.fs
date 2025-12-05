namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6467 =
    | Foo of Foo6466
    | Bar

[<RequireQualifiedAccess>]
module Foo6467 =
    let foo: Foo6467 = Foo6467.Foo Foo6466.foo

    let tryGetFoo (foo: Foo6467) : Foo6466 option =
        match foo with
        | Foo6467.Foo foo -> Some foo
        | Foo6467.Bar -> None
