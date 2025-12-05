namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4067 =
    | Foo of Foo4066
    | Bar

[<RequireQualifiedAccess>]
module Foo4067 =
    let foo: Foo4067 = Foo4067.Foo Foo4066.foo

    let tryGetFoo (foo: Foo4067) : Foo4066 option =
        match foo with
        | Foo4067.Foo foo -> Some foo
        | Foo4067.Bar -> None
