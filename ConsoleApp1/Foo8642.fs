namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8642 =
    | Foo of Foo8641
    | Bar

[<RequireQualifiedAccess>]
module Foo8642 =
    let foo: Foo8642 = Foo8642.Foo Foo8641.foo

    let tryGetFoo (foo: Foo8642) : Foo8641 option =
        match foo with
        | Foo8642.Foo foo -> Some foo
        | Foo8642.Bar -> None
