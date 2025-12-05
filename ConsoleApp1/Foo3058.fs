namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3058 =
    | Foo of Foo3057
    | Bar

[<RequireQualifiedAccess>]
module Foo3058 =
    let foo: Foo3058 = Foo3058.Foo Foo3057.foo

    let tryGetFoo (foo: Foo3058) : Foo3057 option =
        match foo with
        | Foo3058.Foo foo -> Some foo
        | Foo3058.Bar -> None
