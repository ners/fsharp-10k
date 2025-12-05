namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3325 =
    | Foo of Foo3324
    | Bar

[<RequireQualifiedAccess>]
module Foo3325 =
    let foo: Foo3325 = Foo3325.Foo Foo3324.foo

    let tryGetFoo (foo: Foo3325) : Foo3324 option =
        match foo with
        | Foo3325.Foo foo -> Some foo
        | Foo3325.Bar -> None
