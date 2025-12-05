namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2017 =
    | Foo of Foo2016
    | Bar

[<RequireQualifiedAccess>]
module Foo2017 =
    let foo: Foo2017 = Foo2017.Foo Foo2016.foo

    let tryGetFoo (foo: Foo2017) : Foo2016 option =
        match foo with
        | Foo2017.Foo foo -> Some foo
        | Foo2017.Bar -> None
