namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4236 =
    | Foo of Foo4235
    | Bar

[<RequireQualifiedAccess>]
module Foo4236 =
    let foo: Foo4236 = Foo4236.Foo Foo4235.foo

    let tryGetFoo (foo: Foo4236) : Foo4235 option =
        match foo with
        | Foo4236.Foo foo -> Some foo
        | Foo4236.Bar -> None
