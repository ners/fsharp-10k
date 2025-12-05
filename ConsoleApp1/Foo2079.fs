namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2079 =
    | Foo of Foo2078
    | Bar

[<RequireQualifiedAccess>]
module Foo2079 =
    let foo: Foo2079 = Foo2079.Foo Foo2078.foo

    let tryGetFoo (foo: Foo2079) : Foo2078 option =
        match foo with
        | Foo2079.Foo foo -> Some foo
        | Foo2079.Bar -> None
