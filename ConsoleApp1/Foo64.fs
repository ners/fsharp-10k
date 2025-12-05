namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo64 =
    | Foo of Foo63
    | Bar

[<RequireQualifiedAccess>]
module Foo64 =
    let foo: Foo64 = Foo64.Foo Foo63.foo

    let tryGetFoo (foo: Foo64) : Foo63 option =
        match foo with
        | Foo64.Foo foo -> Some foo
        | Foo64.Bar -> None
