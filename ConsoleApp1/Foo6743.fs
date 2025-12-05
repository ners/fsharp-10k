namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6743 =
    | Foo of Foo6742
    | Bar

[<RequireQualifiedAccess>]
module Foo6743 =
    let foo: Foo6743 = Foo6743.Foo Foo6742.foo

    let tryGetFoo (foo: Foo6743) : Foo6742 option =
        match foo with
        | Foo6743.Foo foo -> Some foo
        | Foo6743.Bar -> None
