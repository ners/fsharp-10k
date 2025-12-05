namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo96 =
    | Foo of Foo95
    | Bar

[<RequireQualifiedAccess>]
module Foo96 =
    let foo: Foo96 = Foo96.Foo Foo95.foo

    let tryGetFoo (foo: Foo96) : Foo95 option =
        match foo with
        | Foo96.Foo foo -> Some foo
        | Foo96.Bar -> None
