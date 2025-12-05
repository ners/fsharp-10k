namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2015 =
    | Foo of Foo2014
    | Bar

[<RequireQualifiedAccess>]
module Foo2015 =
    let foo: Foo2015 = Foo2015.Foo Foo2014.foo

    let tryGetFoo (foo: Foo2015) : Foo2014 option =
        match foo with
        | Foo2015.Foo foo -> Some foo
        | Foo2015.Bar -> None
