namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8550 =
    | Foo of Foo8549
    | Bar

[<RequireQualifiedAccess>]
module Foo8550 =
    let foo: Foo8550 = Foo8550.Foo Foo8549.foo

    let tryGetFoo (foo: Foo8550) : Foo8549 option =
        match foo with
        | Foo8550.Foo foo -> Some foo
        | Foo8550.Bar -> None
