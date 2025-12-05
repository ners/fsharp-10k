namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo377 =
    | Foo of Foo376
    | Bar

[<RequireQualifiedAccess>]
module Foo377 =
    let foo: Foo377 = Foo377.Foo Foo376.foo

    let tryGetFoo (foo: Foo377) : Foo376 option =
        match foo with
        | Foo377.Foo foo -> Some foo
        | Foo377.Bar -> None
