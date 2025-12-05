namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo624 =
    | Foo of Foo623
    | Bar

[<RequireQualifiedAccess>]
module Foo624 =
    let foo: Foo624 = Foo624.Foo Foo623.foo

    let tryGetFoo (foo: Foo624) : Foo623 option =
        match foo with
        | Foo624.Foo foo -> Some foo
        | Foo624.Bar -> None
