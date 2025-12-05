namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4807 =
    | Foo of Foo4806
    | Bar

[<RequireQualifiedAccess>]
module Foo4807 =
    let foo: Foo4807 = Foo4807.Foo Foo4806.foo

    let tryGetFoo (foo: Foo4807) : Foo4806 option =
        match foo with
        | Foo4807.Foo foo -> Some foo
        | Foo4807.Bar -> None
