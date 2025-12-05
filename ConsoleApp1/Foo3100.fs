namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3100 =
    | Foo of Foo3099
    | Bar

[<RequireQualifiedAccess>]
module Foo3100 =
    let foo: Foo3100 = Foo3100.Foo Foo3099.foo

    let tryGetFoo (foo: Foo3100) : Foo3099 option =
        match foo with
        | Foo3100.Foo foo -> Some foo
        | Foo3100.Bar -> None
