namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5095 =
    | Foo of Foo5094
    | Bar

[<RequireQualifiedAccess>]
module Foo5095 =
    let foo: Foo5095 = Foo5095.Foo Foo5094.foo

    let tryGetFoo (foo: Foo5095) : Foo5094 option =
        match foo with
        | Foo5095.Foo foo -> Some foo
        | Foo5095.Bar -> None
