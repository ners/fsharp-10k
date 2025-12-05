namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo528 =
    | Foo of Foo527
    | Bar

[<RequireQualifiedAccess>]
module Foo528 =
    let foo: Foo528 = Foo528.Foo Foo527.foo

    let tryGetFoo (foo: Foo528) : Foo527 option =
        match foo with
        | Foo528.Foo foo -> Some foo
        | Foo528.Bar -> None
