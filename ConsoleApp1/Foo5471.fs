namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5471 =
    | Foo of Foo5470
    | Bar

[<RequireQualifiedAccess>]
module Foo5471 =
    let foo: Foo5471 = Foo5471.Foo Foo5470.foo

    let tryGetFoo (foo: Foo5471) : Foo5470 option =
        match foo with
        | Foo5471.Foo foo -> Some foo
        | Foo5471.Bar -> None
