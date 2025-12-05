namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo33 =
    | Foo of Foo32
    | Bar

[<RequireQualifiedAccess>]
module Foo33 =
    let foo: Foo33 = Foo33.Foo Foo32.foo

    let tryGetFoo (foo: Foo33) : Foo32 option =
        match foo with
        | Foo33.Foo foo -> Some foo
        | Foo33.Bar -> None
