namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo100 =
    | Foo of Foo99
    | Bar

[<RequireQualifiedAccess>]
module Foo100 =
    let foo: Foo100 = Foo100.Foo Foo99.foo

    let tryGetFoo (foo: Foo100) : Foo99 option =
        match foo with
        | Foo100.Foo foo -> Some foo
        | Foo100.Bar -> None
