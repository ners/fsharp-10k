namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3423 =
    | Foo of Foo3422
    | Bar

[<RequireQualifiedAccess>]
module Foo3423 =
    let foo: Foo3423 = Foo3423.Foo Foo3422.foo

    let tryGetFoo (foo: Foo3423) : Foo3422 option =
        match foo with
        | Foo3423.Foo foo -> Some foo
        | Foo3423.Bar -> None
