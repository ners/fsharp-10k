namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4697 =
    | Foo of Foo4696
    | Bar

[<RequireQualifiedAccess>]
module Foo4697 =
    let foo: Foo4697 = Foo4697.Foo Foo4696.foo

    let tryGetFoo (foo: Foo4697) : Foo4696 option =
        match foo with
        | Foo4697.Foo foo -> Some foo
        | Foo4697.Bar -> None
