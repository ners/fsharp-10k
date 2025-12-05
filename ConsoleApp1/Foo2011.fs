namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2011 =
    | Foo of Foo2010
    | Bar

[<RequireQualifiedAccess>]
module Foo2011 =
    let foo: Foo2011 = Foo2011.Foo Foo2010.foo

    let tryGetFoo (foo: Foo2011) : Foo2010 option =
        match foo with
        | Foo2011.Foo foo -> Some foo
        | Foo2011.Bar -> None
