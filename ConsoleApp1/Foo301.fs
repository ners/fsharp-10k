namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo301 =
    | Foo of Foo300
    | Bar

[<RequireQualifiedAccess>]
module Foo301 =
    let foo: Foo301 = Foo301.Foo Foo300.foo

    let tryGetFoo (foo: Foo301) : Foo300 option =
        match foo with
        | Foo301.Foo foo -> Some foo
        | Foo301.Bar -> None
