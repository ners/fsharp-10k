namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo649 =
    | Foo of Foo648
    | Bar

[<RequireQualifiedAccess>]
module Foo649 =
    let foo: Foo649 = Foo649.Foo Foo648.foo

    let tryGetFoo (foo: Foo649) : Foo648 option =
        match foo with
        | Foo649.Foo foo -> Some foo
        | Foo649.Bar -> None
