namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3648 =
    | Foo of Foo3647
    | Bar

[<RequireQualifiedAccess>]
module Foo3648 =
    let foo: Foo3648 = Foo3648.Foo Foo3647.foo

    let tryGetFoo (foo: Foo3648) : Foo3647 option =
        match foo with
        | Foo3648.Foo foo -> Some foo
        | Foo3648.Bar -> None
