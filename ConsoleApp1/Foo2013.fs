namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2013 =
    | Foo of Foo2012
    | Bar

[<RequireQualifiedAccess>]
module Foo2013 =
    let foo: Foo2013 = Foo2013.Foo Foo2012.foo

    let tryGetFoo (foo: Foo2013) : Foo2012 option =
        match foo with
        | Foo2013.Foo foo -> Some foo
        | Foo2013.Bar -> None
