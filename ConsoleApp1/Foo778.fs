namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo778 =
    | Foo of Foo777
    | Bar

[<RequireQualifiedAccess>]
module Foo778 =
    let foo: Foo778 = Foo778.Foo Foo777.foo

    let tryGetFoo (foo: Foo778) : Foo777 option =
        match foo with
        | Foo778.Foo foo -> Some foo
        | Foo778.Bar -> None
