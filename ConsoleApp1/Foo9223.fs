namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9223 =
    | Foo of Foo9222
    | Bar

[<RequireQualifiedAccess>]
module Foo9223 =
    let foo: Foo9223 = Foo9223.Foo Foo9222.foo

    let tryGetFoo (foo: Foo9223) : Foo9222 option =
        match foo with
        | Foo9223.Foo foo -> Some foo
        | Foo9223.Bar -> None
