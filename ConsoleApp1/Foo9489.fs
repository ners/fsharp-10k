namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9489 =
    | Foo of Foo9488
    | Bar

[<RequireQualifiedAccess>]
module Foo9489 =
    let foo: Foo9489 = Foo9489.Foo Foo9488.foo

    let tryGetFoo (foo: Foo9489) : Foo9488 option =
        match foo with
        | Foo9489.Foo foo -> Some foo
        | Foo9489.Bar -> None
