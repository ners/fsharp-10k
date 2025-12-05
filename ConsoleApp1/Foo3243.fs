namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3243 =
    | Foo of Foo3242
    | Bar

[<RequireQualifiedAccess>]
module Foo3243 =
    let foo: Foo3243 = Foo3243.Foo Foo3242.foo

    let tryGetFoo (foo: Foo3243) : Foo3242 option =
        match foo with
        | Foo3243.Foo foo -> Some foo
        | Foo3243.Bar -> None
