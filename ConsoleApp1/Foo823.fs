namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo823 =
    | Foo of Foo822
    | Bar

[<RequireQualifiedAccess>]
module Foo823 =
    let foo: Foo823 = Foo823.Foo Foo822.foo

    let tryGetFoo (foo: Foo823) : Foo822 option =
        match foo with
        | Foo823.Foo foo -> Some foo
        | Foo823.Bar -> None
