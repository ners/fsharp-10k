namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo343 =
    | Foo of Foo342
    | Bar

[<RequireQualifiedAccess>]
module Foo343 =
    let foo: Foo343 = Foo343.Foo Foo342.foo

    let tryGetFoo (foo: Foo343) : Foo342 option =
        match foo with
        | Foo343.Foo foo -> Some foo
        | Foo343.Bar -> None
