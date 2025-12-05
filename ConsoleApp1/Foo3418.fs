namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3418 =
    | Foo of Foo3417
    | Bar

[<RequireQualifiedAccess>]
module Foo3418 =
    let foo: Foo3418 = Foo3418.Foo Foo3417.foo

    let tryGetFoo (foo: Foo3418) : Foo3417 option =
        match foo with
        | Foo3418.Foo foo -> Some foo
        | Foo3418.Bar -> None
