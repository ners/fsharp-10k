namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5141 =
    | Foo of Foo5140
    | Bar

[<RequireQualifiedAccess>]
module Foo5141 =
    let foo: Foo5141 = Foo5141.Foo Foo5140.foo

    let tryGetFoo (foo: Foo5141) : Foo5140 option =
        match foo with
        | Foo5141.Foo foo -> Some foo
        | Foo5141.Bar -> None
