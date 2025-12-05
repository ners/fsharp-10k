namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4353 =
    | Foo of Foo4352
    | Bar

[<RequireQualifiedAccess>]
module Foo4353 =
    let foo: Foo4353 = Foo4353.Foo Foo4352.foo

    let tryGetFoo (foo: Foo4353) : Foo4352 option =
        match foo with
        | Foo4353.Foo foo -> Some foo
        | Foo4353.Bar -> None
