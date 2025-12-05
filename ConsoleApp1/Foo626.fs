namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo626 =
    | Foo of Foo625
    | Bar

[<RequireQualifiedAccess>]
module Foo626 =
    let foo: Foo626 = Foo626.Foo Foo625.foo

    let tryGetFoo (foo: Foo626) : Foo625 option =
        match foo with
        | Foo626.Foo foo -> Some foo
        | Foo626.Bar -> None
