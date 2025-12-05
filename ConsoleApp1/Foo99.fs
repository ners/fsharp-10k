namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo99 =
    | Foo of Foo98
    | Bar

[<RequireQualifiedAccess>]
module Foo99 =
    let foo: Foo99 = Foo99.Foo Foo98.foo

    let tryGetFoo (foo: Foo99) : Foo98 option =
        match foo with
        | Foo99.Foo foo -> Some foo
        | Foo99.Bar -> None
