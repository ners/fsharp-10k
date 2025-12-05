namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5698 =
    | Foo of Foo5697
    | Bar

[<RequireQualifiedAccess>]
module Foo5698 =
    let foo: Foo5698 = Foo5698.Foo Foo5697.foo

    let tryGetFoo (foo: Foo5698) : Foo5697 option =
        match foo with
        | Foo5698.Foo foo -> Some foo
        | Foo5698.Bar -> None
