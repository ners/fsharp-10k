namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2100 =
    | Foo of Foo2099
    | Bar

[<RequireQualifiedAccess>]
module Foo2100 =
    let foo: Foo2100 = Foo2100.Foo Foo2099.foo

    let tryGetFoo (foo: Foo2100) : Foo2099 option =
        match foo with
        | Foo2100.Foo foo -> Some foo
        | Foo2100.Bar -> None
