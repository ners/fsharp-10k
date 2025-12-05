namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo522 =
    | Foo of Foo521
    | Bar

[<RequireQualifiedAccess>]
module Foo522 =
    let foo: Foo522 = Foo522.Foo Foo521.foo

    let tryGetFoo (foo: Foo522) : Foo521 option =
        match foo with
        | Foo522.Foo foo -> Some foo
        | Foo522.Bar -> None
