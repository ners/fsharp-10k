namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo101 =
    | Foo of Foo100
    | Bar

[<RequireQualifiedAccess>]
module Foo101 =
    let foo: Foo101 = Foo101.Foo Foo100.foo

    let tryGetFoo (foo: Foo101) : Foo100 option =
        match foo with
        | Foo101.Foo foo -> Some foo
        | Foo101.Bar -> None
