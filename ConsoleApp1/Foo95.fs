namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo95 =
    | Foo of Foo94
    | Bar

[<RequireQualifiedAccess>]
module Foo95 =
    let foo: Foo95 = Foo95.Foo Foo94.foo

    let tryGetFoo (foo: Foo95) : Foo94 option =
        match foo with
        | Foo95.Foo foo -> Some foo
        | Foo95.Bar -> None
