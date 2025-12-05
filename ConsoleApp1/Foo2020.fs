namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2020 =
    | Foo of Foo2019
    | Bar

[<RequireQualifiedAccess>]
module Foo2020 =
    let foo: Foo2020 = Foo2020.Foo Foo2019.foo

    let tryGetFoo (foo: Foo2020) : Foo2019 option =
        match foo with
        | Foo2020.Foo foo -> Some foo
        | Foo2020.Bar -> None
