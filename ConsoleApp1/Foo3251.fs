namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3251 =
    | Foo of Foo3250
    | Bar

[<RequireQualifiedAccess>]
module Foo3251 =
    let foo: Foo3251 = Foo3251.Foo Foo3250.foo

    let tryGetFoo (foo: Foo3251) : Foo3250 option =
        match foo with
        | Foo3251.Foo foo -> Some foo
        | Foo3251.Bar -> None
