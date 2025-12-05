namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3319 =
    | Foo of Foo3318
    | Bar

[<RequireQualifiedAccess>]
module Foo3319 =
    let foo: Foo3319 = Foo3319.Foo Foo3318.foo

    let tryGetFoo (foo: Foo3319) : Foo3318 option =
        match foo with
        | Foo3319.Foo foo -> Some foo
        | Foo3319.Bar -> None
