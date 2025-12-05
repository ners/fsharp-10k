namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4116 =
    | Foo of Foo4115
    | Bar

[<RequireQualifiedAccess>]
module Foo4116 =
    let foo: Foo4116 = Foo4116.Foo Foo4115.foo

    let tryGetFoo (foo: Foo4116) : Foo4115 option =
        match foo with
        | Foo4116.Foo foo -> Some foo
        | Foo4116.Bar -> None
