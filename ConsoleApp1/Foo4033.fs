namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4033 =
    | Foo of Foo4032
    | Bar

[<RequireQualifiedAccess>]
module Foo4033 =
    let foo: Foo4033 = Foo4033.Foo Foo4032.foo

    let tryGetFoo (foo: Foo4033) : Foo4032 option =
        match foo with
        | Foo4033.Foo foo -> Some foo
        | Foo4033.Bar -> None
