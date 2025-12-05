namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3322 =
    | Foo of Foo3321
    | Bar

[<RequireQualifiedAccess>]
module Foo3322 =
    let foo: Foo3322 = Foo3322.Foo Foo3321.foo

    let tryGetFoo (foo: Foo3322) : Foo3321 option =
        match foo with
        | Foo3322.Foo foo -> Some foo
        | Foo3322.Bar -> None
