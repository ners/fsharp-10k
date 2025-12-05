namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo63 =
    | Foo of Foo62
    | Bar

[<RequireQualifiedAccess>]
module Foo63 =
    let foo: Foo63 = Foo63.Foo Foo62.foo

    let tryGetFoo (foo: Foo63) : Foo62 option =
        match foo with
        | Foo63.Foo foo -> Some foo
        | Foo63.Bar -> None
