namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2016 =
    | Foo of Foo2015
    | Bar

[<RequireQualifiedAccess>]
module Foo2016 =
    let foo: Foo2016 = Foo2016.Foo Foo2015.foo

    let tryGetFoo (foo: Foo2016) : Foo2015 option =
        match foo with
        | Foo2016.Foo foo -> Some foo
        | Foo2016.Bar -> None
