namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1164 =
    | Foo of Foo1163
    | Bar

[<RequireQualifiedAccess>]
module Foo1164 =
    let foo: Foo1164 = Foo1164.Foo Foo1163.foo

    let tryGetFoo (foo: Foo1164) : Foo1163 option =
        match foo with
        | Foo1164.Foo foo -> Some foo
        | Foo1164.Bar -> None
