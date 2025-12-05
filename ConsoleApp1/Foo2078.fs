namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2078 =
    | Foo of Foo2077
    | Bar

[<RequireQualifiedAccess>]
module Foo2078 =
    let foo: Foo2078 = Foo2078.Foo Foo2077.foo

    let tryGetFoo (foo: Foo2078) : Foo2077 option =
        match foo with
        | Foo2078.Foo foo -> Some foo
        | Foo2078.Bar -> None
