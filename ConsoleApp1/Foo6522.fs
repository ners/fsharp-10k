namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6522 =
    | Foo of Foo6521
    | Bar

[<RequireQualifiedAccess>]
module Foo6522 =
    let foo: Foo6522 = Foo6522.Foo Foo6521.foo

    let tryGetFoo (foo: Foo6522) : Foo6521 option =
        match foo with
        | Foo6522.Foo foo -> Some foo
        | Foo6522.Bar -> None
