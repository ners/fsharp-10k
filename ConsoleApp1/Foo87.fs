namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo87 =
    | Foo of Foo86
    | Bar

[<RequireQualifiedAccess>]
module Foo87 =
    let foo: Foo87 = Foo87.Foo Foo86.foo

    let tryGetFoo (foo: Foo87) : Foo86 option =
        match foo with
        | Foo87.Foo foo -> Some foo
        | Foo87.Bar -> None
