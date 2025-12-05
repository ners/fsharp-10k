namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3196 =
    | Foo of Foo3195
    | Bar

[<RequireQualifiedAccess>]
module Foo3196 =
    let foo: Foo3196 = Foo3196.Foo Foo3195.foo

    let tryGetFoo (foo: Foo3196) : Foo3195 option =
        match foo with
        | Foo3196.Foo foo -> Some foo
        | Foo3196.Bar -> None
