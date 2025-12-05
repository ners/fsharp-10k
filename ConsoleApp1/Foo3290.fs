namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3290 =
    | Foo of Foo3289
    | Bar

[<RequireQualifiedAccess>]
module Foo3290 =
    let foo: Foo3290 = Foo3290.Foo Foo3289.foo

    let tryGetFoo (foo: Foo3290) : Foo3289 option =
        match foo with
        | Foo3290.Foo foo -> Some foo
        | Foo3290.Bar -> None
