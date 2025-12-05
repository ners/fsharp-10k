namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5094 =
    | Foo of Foo5093
    | Bar

[<RequireQualifiedAccess>]
module Foo5094 =
    let foo: Foo5094 = Foo5094.Foo Foo5093.foo

    let tryGetFoo (foo: Foo5094) : Foo5093 option =
        match foo with
        | Foo5094.Foo foo -> Some foo
        | Foo5094.Bar -> None
