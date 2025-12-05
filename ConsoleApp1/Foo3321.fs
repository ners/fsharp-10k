namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3321 =
    | Foo of Foo3320
    | Bar

[<RequireQualifiedAccess>]
module Foo3321 =
    let foo: Foo3321 = Foo3321.Foo Foo3320.foo

    let tryGetFoo (foo: Foo3321) : Foo3320 option =
        match foo with
        | Foo3321.Foo foo -> Some foo
        | Foo3321.Bar -> None
