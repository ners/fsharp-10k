namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6049 =
    | Foo of Foo6048
    | Bar

[<RequireQualifiedAccess>]
module Foo6049 =
    let foo: Foo6049 = Foo6049.Foo Foo6048.foo

    let tryGetFoo (foo: Foo6049) : Foo6048 option =
        match foo with
        | Foo6049.Foo foo -> Some foo
        | Foo6049.Bar -> None
