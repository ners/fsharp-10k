namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3508 =
    | Foo of Foo3507
    | Bar

[<RequireQualifiedAccess>]
module Foo3508 =
    let foo: Foo3508 = Foo3508.Foo Foo3507.foo

    let tryGetFoo (foo: Foo3508) : Foo3507 option =
        match foo with
        | Foo3508.Foo foo -> Some foo
        | Foo3508.Bar -> None
