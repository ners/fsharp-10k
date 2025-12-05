namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3154 =
    | Foo of Foo3153
    | Bar

[<RequireQualifiedAccess>]
module Foo3154 =
    let foo: Foo3154 = Foo3154.Foo Foo3153.foo

    let tryGetFoo (foo: Foo3154) : Foo3153 option =
        match foo with
        | Foo3154.Foo foo -> Some foo
        | Foo3154.Bar -> None
