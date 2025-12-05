namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2018 =
    | Foo of Foo2017
    | Bar

[<RequireQualifiedAccess>]
module Foo2018 =
    let foo: Foo2018 = Foo2018.Foo Foo2017.foo

    let tryGetFoo (foo: Foo2018) : Foo2017 option =
        match foo with
        | Foo2018.Foo foo -> Some foo
        | Foo2018.Bar -> None
