namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6164 =
    | Foo of Foo6163
    | Bar

[<RequireQualifiedAccess>]
module Foo6164 =
    let foo: Foo6164 = Foo6164.Foo Foo6163.foo

    let tryGetFoo (foo: Foo6164) : Foo6163 option =
        match foo with
        | Foo6164.Foo foo -> Some foo
        | Foo6164.Bar -> None
