namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo285 =
    | Foo of Foo284
    | Bar

[<RequireQualifiedAccess>]
module Foo285 =
    let foo: Foo285 = Foo285.Foo Foo284.foo

    let tryGetFoo (foo: Foo285) : Foo284 option =
        match foo with
        | Foo285.Foo foo -> Some foo
        | Foo285.Bar -> None
