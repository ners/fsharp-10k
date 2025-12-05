namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5836 =
    | Foo of Foo5835
    | Bar

[<RequireQualifiedAccess>]
module Foo5836 =
    let foo: Foo5836 = Foo5836.Foo Foo5835.foo

    let tryGetFoo (foo: Foo5836) : Foo5835 option =
        match foo with
        | Foo5836.Foo foo -> Some foo
        | Foo5836.Bar -> None
