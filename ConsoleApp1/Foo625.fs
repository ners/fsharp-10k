namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo625 =
    | Foo of Foo624
    | Bar

[<RequireQualifiedAccess>]
module Foo625 =
    let foo: Foo625 = Foo625.Foo Foo624.foo

    let tryGetFoo (foo: Foo625) : Foo624 option =
        match foo with
        | Foo625.Foo foo -> Some foo
        | Foo625.Bar -> None
