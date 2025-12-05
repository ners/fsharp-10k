namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo342 =
    | Foo of Foo341
    | Bar

[<RequireQualifiedAccess>]
module Foo342 =
    let foo: Foo342 = Foo342.Foo Foo341.foo

    let tryGetFoo (foo: Foo342) : Foo341 option =
        match foo with
        | Foo342.Foo foo -> Some foo
        | Foo342.Bar -> None
