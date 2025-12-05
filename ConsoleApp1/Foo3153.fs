namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3153 =
    | Foo of Foo3152
    | Bar

[<RequireQualifiedAccess>]
module Foo3153 =
    let foo: Foo3153 = Foo3153.Foo Foo3152.foo

    let tryGetFoo (foo: Foo3153) : Foo3152 option =
        match foo with
        | Foo3153.Foo foo -> Some foo
        | Foo3153.Bar -> None
