namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5825 =
    | Foo of Foo5824
    | Bar

[<RequireQualifiedAccess>]
module Foo5825 =
    let foo: Foo5825 = Foo5825.Foo Foo5824.foo

    let tryGetFoo (foo: Foo5825) : Foo5824 option =
        match foo with
        | Foo5825.Foo foo -> Some foo
        | Foo5825.Bar -> None
