namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8433 =
    | Foo of Foo8432
    | Bar

[<RequireQualifiedAccess>]
module Foo8433 =
    let foo: Foo8433 = Foo8433.Foo Foo8432.foo

    let tryGetFoo (foo: Foo8433) : Foo8432 option =
        match foo with
        | Foo8433.Foo foo -> Some foo
        | Foo8433.Bar -> None
