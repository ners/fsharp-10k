namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2184 =
    | Foo of Foo2183
    | Bar

[<RequireQualifiedAccess>]
module Foo2184 =
    let foo: Foo2184 = Foo2184.Foo Foo2183.foo

    let tryGetFoo (foo: Foo2184) : Foo2183 option =
        match foo with
        | Foo2184.Foo foo -> Some foo
        | Foo2184.Bar -> None
