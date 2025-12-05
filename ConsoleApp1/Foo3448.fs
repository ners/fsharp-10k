namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3448 =
    | Foo of Foo3447
    | Bar

[<RequireQualifiedAccess>]
module Foo3448 =
    let foo: Foo3448 = Foo3448.Foo Foo3447.foo

    let tryGetFoo (foo: Foo3448) : Foo3447 option =
        match foo with
        | Foo3448.Foo foo -> Some foo
        | Foo3448.Bar -> None
