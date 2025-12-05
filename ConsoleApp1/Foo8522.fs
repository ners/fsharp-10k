namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8522 =
    | Foo of Foo8521
    | Bar

[<RequireQualifiedAccess>]
module Foo8522 =
    let foo: Foo8522 = Foo8522.Foo Foo8521.foo

    let tryGetFoo (foo: Foo8522) : Foo8521 option =
        match foo with
        | Foo8522.Foo foo -> Some foo
        | Foo8522.Bar -> None
