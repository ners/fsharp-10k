namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3215 =
    | Foo of Foo3214
    | Bar

[<RequireQualifiedAccess>]
module Foo3215 =
    let foo: Foo3215 = Foo3215.Foo Foo3214.foo

    let tryGetFoo (foo: Foo3215) : Foo3214 option =
        match foo with
        | Foo3215.Foo foo -> Some foo
        | Foo3215.Bar -> None
