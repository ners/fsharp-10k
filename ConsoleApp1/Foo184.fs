namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo184 =
    | Foo of Foo183
    | Bar

[<RequireQualifiedAccess>]
module Foo184 =
    let foo: Foo184 = Foo184.Foo Foo183.foo

    let tryGetFoo (foo: Foo184) : Foo183 option =
        match foo with
        | Foo184.Foo foo -> Some foo
        | Foo184.Bar -> None
