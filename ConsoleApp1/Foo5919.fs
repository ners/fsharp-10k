namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5919 =
    | Foo of Foo5918
    | Bar

[<RequireQualifiedAccess>]
module Foo5919 =
    let foo: Foo5919 = Foo5919.Foo Foo5918.foo

    let tryGetFoo (foo: Foo5919) : Foo5918 option =
        match foo with
        | Foo5919.Foo foo -> Some foo
        | Foo5919.Bar -> None
