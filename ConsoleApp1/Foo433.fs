namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo433 =
    | Foo of Foo432
    | Bar

[<RequireQualifiedAccess>]
module Foo433 =
    let foo: Foo433 = Foo433.Foo Foo432.foo

    let tryGetFoo (foo: Foo433) : Foo432 option =
        match foo with
        | Foo433.Foo foo -> Some foo
        | Foo433.Bar -> None
