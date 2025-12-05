namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo575 =
    | Foo of Foo574
    | Bar

[<RequireQualifiedAccess>]
module Foo575 =
    let foo: Foo575 = Foo575.Foo Foo574.foo

    let tryGetFoo (foo: Foo575) : Foo574 option =
        match foo with
        | Foo575.Foo foo -> Some foo
        | Foo575.Bar -> None
