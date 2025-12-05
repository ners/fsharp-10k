namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6187 =
    | Foo of Foo6186
    | Bar

[<RequireQualifiedAccess>]
module Foo6187 =
    let foo: Foo6187 = Foo6187.Foo Foo6186.foo

    let tryGetFoo (foo: Foo6187) : Foo6186 option =
        match foo with
        | Foo6187.Foo foo -> Some foo
        | Foo6187.Bar -> None
