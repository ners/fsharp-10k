namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4170 =
    | Foo of Foo4169
    | Bar

[<RequireQualifiedAccess>]
module Foo4170 =
    let foo: Foo4170 = Foo4170.Foo Foo4169.foo

    let tryGetFoo (foo: Foo4170) : Foo4169 option =
        match foo with
        | Foo4170.Foo foo -> Some foo
        | Foo4170.Bar -> None
