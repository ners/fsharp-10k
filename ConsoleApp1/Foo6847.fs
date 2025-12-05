namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6847 =
    | Foo of Foo6846
    | Bar

[<RequireQualifiedAccess>]
module Foo6847 =
    let foo: Foo6847 = Foo6847.Foo Foo6846.foo

    let tryGetFoo (foo: Foo6847) : Foo6846 option =
        match foo with
        | Foo6847.Foo foo -> Some foo
        | Foo6847.Bar -> None
