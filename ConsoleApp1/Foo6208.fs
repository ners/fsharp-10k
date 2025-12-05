namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6208 =
    | Foo of Foo6207
    | Bar

[<RequireQualifiedAccess>]
module Foo6208 =
    let foo: Foo6208 = Foo6208.Foo Foo6207.foo

    let tryGetFoo (foo: Foo6208) : Foo6207 option =
        match foo with
        | Foo6208.Foo foo -> Some foo
        | Foo6208.Bar -> None
