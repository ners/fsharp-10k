namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4354 =
    | Foo of Foo4353
    | Bar

[<RequireQualifiedAccess>]
module Foo4354 =
    let foo: Foo4354 = Foo4354.Foo Foo4353.foo

    let tryGetFoo (foo: Foo4354) : Foo4353 option =
        match foo with
        | Foo4354.Foo foo -> Some foo
        | Foo4354.Bar -> None
