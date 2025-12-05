namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6493 =
    | Foo of Foo6492
    | Bar

[<RequireQualifiedAccess>]
module Foo6493 =
    let foo: Foo6493 = Foo6493.Foo Foo6492.foo

    let tryGetFoo (foo: Foo6493) : Foo6492 option =
        match foo with
        | Foo6493.Foo foo -> Some foo
        | Foo6493.Bar -> None
