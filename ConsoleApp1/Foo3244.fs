namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3244 =
    | Foo of Foo3243
    | Bar

[<RequireQualifiedAccess>]
module Foo3244 =
    let foo: Foo3244 = Foo3244.Foo Foo3243.foo

    let tryGetFoo (foo: Foo3244) : Foo3243 option =
        match foo with
        | Foo3244.Foo foo -> Some foo
        | Foo3244.Bar -> None
