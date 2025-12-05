namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo743 =
    | Foo of Foo742
    | Bar

[<RequireQualifiedAccess>]
module Foo743 =
    let foo: Foo743 = Foo743.Foo Foo742.foo

    let tryGetFoo (foo: Foo743) : Foo742 option =
        match foo with
        | Foo743.Foo foo -> Some foo
        | Foo743.Bar -> None
