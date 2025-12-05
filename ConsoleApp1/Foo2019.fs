namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2019 =
    | Foo of Foo2018
    | Bar

[<RequireQualifiedAccess>]
module Foo2019 =
    let foo: Foo2019 = Foo2019.Foo Foo2018.foo

    let tryGetFoo (foo: Foo2019) : Foo2018 option =
        match foo with
        | Foo2019.Foo foo -> Some foo
        | Foo2019.Bar -> None
