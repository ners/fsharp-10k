namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3447 =
    | Foo of Foo3446
    | Bar

[<RequireQualifiedAccess>]
module Foo3447 =
    let foo: Foo3447 = Foo3447.Foo Foo3446.foo

    let tryGetFoo (foo: Foo3447) : Foo3446 option =
        match foo with
        | Foo3447.Foo foo -> Some foo
        | Foo3447.Bar -> None
