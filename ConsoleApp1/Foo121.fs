namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo121 =
    | Foo of Foo120
    | Bar

[<RequireQualifiedAccess>]
module Foo121 =
    let foo: Foo121 = Foo121.Foo Foo120.foo

    let tryGetFoo (foo: Foo121) : Foo120 option =
        match foo with
        | Foo121.Foo foo -> Some foo
        | Foo121.Bar -> None
