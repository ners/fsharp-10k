namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2060 =
    | Foo of Foo2059
    | Bar

[<RequireQualifiedAccess>]
module Foo2060 =
    let foo: Foo2060 = Foo2060.Foo Foo2059.foo

    let tryGetFoo (foo: Foo2060) : Foo2059 option =
        match foo with
        | Foo2060.Foo foo -> Some foo
        | Foo2060.Bar -> None
