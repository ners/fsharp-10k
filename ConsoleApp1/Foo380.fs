namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo380 =
    | Foo of Foo379
    | Bar

[<RequireQualifiedAccess>]
module Foo380 =
    let foo: Foo380 = Foo380.Foo Foo379.foo

    let tryGetFoo (foo: Foo380) : Foo379 option =
        match foo with
        | Foo380.Foo foo -> Some foo
        | Foo380.Bar -> None
