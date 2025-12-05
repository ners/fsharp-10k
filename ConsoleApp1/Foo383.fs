namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo383 =
    | Foo of Foo382
    | Bar

[<RequireQualifiedAccess>]
module Foo383 =
    let foo: Foo383 = Foo383.Foo Foo382.foo

    let tryGetFoo (foo: Foo383) : Foo382 option =
        match foo with
        | Foo383.Foo foo -> Some foo
        | Foo383.Bar -> None
