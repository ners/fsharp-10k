namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1739 =
    | Foo of Foo1738
    | Bar

[<RequireQualifiedAccess>]
module Foo1739 =
    let foo: Foo1739 = Foo1739.Foo Foo1738.foo

    let tryGetFoo (foo: Foo1739) : Foo1738 option =
        match foo with
        | Foo1739.Foo foo -> Some foo
        | Foo1739.Bar -> None
