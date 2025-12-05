namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6742 =
    | Foo of Foo6741
    | Bar

[<RequireQualifiedAccess>]
module Foo6742 =
    let foo: Foo6742 = Foo6742.Foo Foo6741.foo

    let tryGetFoo (foo: Foo6742) : Foo6741 option =
        match foo with
        | Foo6742.Foo foo -> Some foo
        | Foo6742.Bar -> None
