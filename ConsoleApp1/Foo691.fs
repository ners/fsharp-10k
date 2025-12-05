namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo691 =
    | Foo of Foo690
    | Bar

[<RequireQualifiedAccess>]
module Foo691 =
    let foo: Foo691 = Foo691.Foo Foo690.foo

    let tryGetFoo (foo: Foo691) : Foo690 option =
        match foo with
        | Foo691.Foo foo -> Some foo
        | Foo691.Bar -> None
