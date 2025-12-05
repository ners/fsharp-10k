namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo504 =
    | Foo of Foo503
    | Bar

[<RequireQualifiedAccess>]
module Foo504 =
    let foo: Foo504 = Foo504.Foo Foo503.foo

    let tryGetFoo (foo: Foo504) : Foo503 option =
        match foo with
        | Foo504.Foo foo -> Some foo
        | Foo504.Bar -> None
