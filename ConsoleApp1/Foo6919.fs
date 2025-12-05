namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6919 =
    | Foo of Foo6918
    | Bar

[<RequireQualifiedAccess>]
module Foo6919 =
    let foo: Foo6919 = Foo6919.Foo Foo6918.foo

    let tryGetFoo (foo: Foo6919) : Foo6918 option =
        match foo with
        | Foo6919.Foo foo -> Some foo
        | Foo6919.Bar -> None
