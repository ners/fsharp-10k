namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1665 =
    | Foo of Foo1664
    | Bar

[<RequireQualifiedAccess>]
module Foo1665 =
    let foo: Foo1665 = Foo1665.Foo Foo1664.foo

    let tryGetFoo (foo: Foo1665) : Foo1664 option =
        match foo with
        | Foo1665.Foo foo -> Some foo
        | Foo1665.Bar -> None
