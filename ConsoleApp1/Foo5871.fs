namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5871 =
    | Foo of Foo5870
    | Bar

[<RequireQualifiedAccess>]
module Foo5871 =
    let foo: Foo5871 = Foo5871.Foo Foo5870.foo

    let tryGetFoo (foo: Foo5871) : Foo5870 option =
        match foo with
        | Foo5871.Foo foo -> Some foo
        | Foo5871.Bar -> None
