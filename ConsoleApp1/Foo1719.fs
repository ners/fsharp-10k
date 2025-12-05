namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1719 =
    | Foo of Foo1718
    | Bar

[<RequireQualifiedAccess>]
module Foo1719 =
    let foo: Foo1719 = Foo1719.Foo Foo1718.foo

    let tryGetFoo (foo: Foo1719) : Foo1718 option =
        match foo with
        | Foo1719.Foo foo -> Some foo
        | Foo1719.Bar -> None
