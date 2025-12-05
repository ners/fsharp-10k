namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3103 =
    | Foo of Foo3102
    | Bar

[<RequireQualifiedAccess>]
module Foo3103 =
    let foo: Foo3103 = Foo3103.Foo Foo3102.foo

    let tryGetFoo (foo: Foo3103) : Foo3102 option =
        match foo with
        | Foo3103.Foo foo -> Some foo
        | Foo3103.Bar -> None
