namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8745 =
    | Foo of Foo8744
    | Bar

[<RequireQualifiedAccess>]
module Foo8745 =
    let foo: Foo8745 = Foo8745.Foo Foo8744.foo

    let tryGetFoo (foo: Foo8745) : Foo8744 option =
        match foo with
        | Foo8745.Foo foo -> Some foo
        | Foo8745.Bar -> None
