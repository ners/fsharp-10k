namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo116 =
    | Foo of Foo115
    | Bar

[<RequireQualifiedAccess>]
module Foo116 =
    let foo: Foo116 = Foo116.Foo Foo115.foo

    let tryGetFoo (foo: Foo116) : Foo115 option =
        match foo with
        | Foo116.Foo foo -> Some foo
        | Foo116.Bar -> None
