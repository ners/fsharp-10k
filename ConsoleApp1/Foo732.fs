namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo732 =
    | Foo of Foo731
    | Bar

[<RequireQualifiedAccess>]
module Foo732 =
    let foo: Foo732 = Foo732.Foo Foo731.foo

    let tryGetFoo (foo: Foo732) : Foo731 option =
        match foo with
        | Foo732.Foo foo -> Some foo
        | Foo732.Bar -> None
