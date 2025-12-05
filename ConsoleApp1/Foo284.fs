namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo284 =
    | Foo of Foo283
    | Bar

[<RequireQualifiedAccess>]
module Foo284 =
    let foo: Foo284 = Foo284.Foo Foo283.foo

    let tryGetFoo (foo: Foo284) : Foo283 option =
        match foo with
        | Foo284.Foo foo -> Some foo
        | Foo284.Bar -> None
