namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2009 =
    | Foo of Foo2008
    | Bar

[<RequireQualifiedAccess>]
module Foo2009 =
    let foo: Foo2009 = Foo2009.Foo Foo2008.foo

    let tryGetFoo (foo: Foo2009) : Foo2008 option =
        match foo with
        | Foo2009.Foo foo -> Some foo
        | Foo2009.Bar -> None
