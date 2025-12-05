namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo562 =
    | Foo of Foo561
    | Bar

[<RequireQualifiedAccess>]
module Foo562 =
    let foo: Foo562 = Foo562.Foo Foo561.foo

    let tryGetFoo (foo: Foo562) : Foo561 option =
        match foo with
        | Foo562.Foo foo -> Some foo
        | Foo562.Bar -> None
