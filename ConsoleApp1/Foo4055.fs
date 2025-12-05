namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4055 =
    | Foo of Foo4054
    | Bar

[<RequireQualifiedAccess>]
module Foo4055 =
    let foo: Foo4055 = Foo4055.Foo Foo4054.foo

    let tryGetFoo (foo: Foo4055) : Foo4054 option =
        match foo with
        | Foo4055.Foo foo -> Some foo
        | Foo4055.Bar -> None
