namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2189 =
    | Foo of Foo2188
    | Bar

[<RequireQualifiedAccess>]
module Foo2189 =
    let foo: Foo2189 = Foo2189.Foo Foo2188.foo

    let tryGetFoo (foo: Foo2189) : Foo2188 option =
        match foo with
        | Foo2189.Foo foo -> Some foo
        | Foo2189.Bar -> None
