namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5203 =
    | Foo of Foo5202
    | Bar

[<RequireQualifiedAccess>]
module Foo5203 =
    let foo: Foo5203 = Foo5203.Foo Foo5202.foo

    let tryGetFoo (foo: Foo5203) : Foo5202 option =
        match foo with
        | Foo5203.Foo foo -> Some foo
        | Foo5203.Bar -> None
