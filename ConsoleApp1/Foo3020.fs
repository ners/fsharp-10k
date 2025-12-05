namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3020 =
    | Foo of Foo3019
    | Bar

[<RequireQualifiedAccess>]
module Foo3020 =
    let foo: Foo3020 = Foo3020.Foo Foo3019.foo

    let tryGetFoo (foo: Foo3020) : Foo3019 option =
        match foo with
        | Foo3020.Foo foo -> Some foo
        | Foo3020.Bar -> None
