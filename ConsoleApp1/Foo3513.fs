namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3513 =
    | Foo of Foo3512
    | Bar

[<RequireQualifiedAccess>]
module Foo3513 =
    let foo: Foo3513 = Foo3513.Foo Foo3512.foo

    let tryGetFoo (foo: Foo3513) : Foo3512 option =
        match foo with
        | Foo3513.Foo foo -> Some foo
        | Foo3513.Bar -> None
