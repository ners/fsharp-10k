namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3120 =
    | Foo of Foo3119
    | Bar

[<RequireQualifiedAccess>]
module Foo3120 =
    let foo: Foo3120 = Foo3120.Foo Foo3119.foo

    let tryGetFoo (foo: Foo3120) : Foo3119 option =
        match foo with
        | Foo3120.Foo foo -> Some foo
        | Foo3120.Bar -> None
