namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9745 =
    | Foo of Foo9744
    | Bar

[<RequireQualifiedAccess>]
module Foo9745 =
    let foo: Foo9745 = Foo9745.Foo Foo9744.foo

    let tryGetFoo (foo: Foo9745) : Foo9744 option =
        match foo with
        | Foo9745.Foo foo -> Some foo
        | Foo9745.Bar -> None
