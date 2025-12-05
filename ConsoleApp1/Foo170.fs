namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo170 =
    | Foo of Foo169
    | Bar

[<RequireQualifiedAccess>]
module Foo170 =
    let foo: Foo170 = Foo170.Foo Foo169.foo

    let tryGetFoo (foo: Foo170) : Foo169 option =
        match foo with
        | Foo170.Foo foo -> Some foo
        | Foo170.Bar -> None
