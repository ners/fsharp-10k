namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2157 =
    | Foo of Foo2156
    | Bar

[<RequireQualifiedAccess>]
module Foo2157 =
    let foo: Foo2157 = Foo2157.Foo Foo2156.foo

    let tryGetFoo (foo: Foo2157) : Foo2156 option =
        match foo with
        | Foo2157.Foo foo -> Some foo
        | Foo2157.Bar -> None
