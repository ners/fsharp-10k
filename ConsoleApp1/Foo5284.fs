namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5284 =
    | Foo of Foo5283
    | Bar

[<RequireQualifiedAccess>]
module Foo5284 =
    let foo: Foo5284 = Foo5284.Foo Foo5283.foo

    let tryGetFoo (foo: Foo5284) : Foo5283 option =
        match foo with
        | Foo5284.Foo foo -> Some foo
        | Foo5284.Bar -> None
