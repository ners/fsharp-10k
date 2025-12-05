namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2012 =
    | Foo of Foo2011
    | Bar

[<RequireQualifiedAccess>]
module Foo2012 =
    let foo: Foo2012 = Foo2012.Foo Foo2011.foo

    let tryGetFoo (foo: Foo2012) : Foo2011 option =
        match foo with
        | Foo2012.Foo foo -> Some foo
        | Foo2012.Bar -> None
