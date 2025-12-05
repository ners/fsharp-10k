namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1766 =
    | Foo of Foo1765
    | Bar

[<RequireQualifiedAccess>]
module Foo1766 =
    let foo: Foo1766 = Foo1766.Foo Foo1765.foo

    let tryGetFoo (foo: Foo1766) : Foo1765 option =
        match foo with
        | Foo1766.Foo foo -> Some foo
        | Foo1766.Bar -> None
