namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3906 =
    | Foo of Foo3905
    | Bar

[<RequireQualifiedAccess>]
module Foo3906 =
    let foo: Foo3906 = Foo3906.Foo Foo3905.foo

    let tryGetFoo (foo: Foo3906) : Foo3905 option =
        match foo with
        | Foo3906.Foo foo -> Some foo
        | Foo3906.Bar -> None
