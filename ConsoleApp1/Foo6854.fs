namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6854 =
    | Foo of Foo6853
    | Bar

[<RequireQualifiedAccess>]
module Foo6854 =
    let foo: Foo6854 = Foo6854.Foo Foo6853.foo

    let tryGetFoo (foo: Foo6854) : Foo6853 option =
        match foo with
        | Foo6854.Foo foo -> Some foo
        | Foo6854.Bar -> None
