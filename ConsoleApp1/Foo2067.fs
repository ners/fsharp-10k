namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2067 =
    | Foo of Foo2066
    | Bar

[<RequireQualifiedAccess>]
module Foo2067 =
    let foo: Foo2067 = Foo2067.Foo Foo2066.foo

    let tryGetFoo (foo: Foo2067) : Foo2066 option =
        match foo with
        | Foo2067.Foo foo -> Some foo
        | Foo2067.Bar -> None
