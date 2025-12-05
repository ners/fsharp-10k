namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2061 =
    | Foo of Foo2060
    | Bar

[<RequireQualifiedAccess>]
module Foo2061 =
    let foo: Foo2061 = Foo2061.Foo Foo2060.foo

    let tryGetFoo (foo: Foo2061) : Foo2060 option =
        match foo with
        | Foo2061.Foo foo -> Some foo
        | Foo2061.Bar -> None
