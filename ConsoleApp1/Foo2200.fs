namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2200 =
    | Foo of Foo2199
    | Bar

[<RequireQualifiedAccess>]
module Foo2200 =
    let foo: Foo2200 = Foo2200.Foo Foo2199.foo

    let tryGetFoo (foo: Foo2200) : Foo2199 option =
        match foo with
        | Foo2200.Foo foo -> Some foo
        | Foo2200.Bar -> None
