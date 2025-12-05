namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo580 =
    | Foo of Foo579
    | Bar

[<RequireQualifiedAccess>]
module Foo580 =
    let foo: Foo580 = Foo580.Foo Foo579.foo

    let tryGetFoo (foo: Foo580) : Foo579 option =
        match foo with
        | Foo580.Foo foo -> Some foo
        | Foo580.Bar -> None
