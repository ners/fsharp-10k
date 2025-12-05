namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6322 =
    | Foo of Foo6321
    | Bar

[<RequireQualifiedAccess>]
module Foo6322 =
    let foo: Foo6322 = Foo6322.Foo Foo6321.foo

    let tryGetFoo (foo: Foo6322) : Foo6321 option =
        match foo with
        | Foo6322.Foo foo -> Some foo
        | Foo6322.Bar -> None
