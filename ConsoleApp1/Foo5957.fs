namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5957 =
    | Foo of Foo5956
    | Bar

[<RequireQualifiedAccess>]
module Foo5957 =
    let foo: Foo5957 = Foo5957.Foo Foo5956.foo

    let tryGetFoo (foo: Foo5957) : Foo5956 option =
        match foo with
        | Foo5957.Foo foo -> Some foo
        | Foo5957.Bar -> None
