namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo321 =
    | Foo of Foo320
    | Bar

[<RequireQualifiedAccess>]
module Foo321 =
    let foo: Foo321 = Foo321.Foo Foo320.foo

    let tryGetFoo (foo: Foo321) : Foo320 option =
        match foo with
        | Foo321.Foo foo -> Some foo
        | Foo321.Bar -> None
