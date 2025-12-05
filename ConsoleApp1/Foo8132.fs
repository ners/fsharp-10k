namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8132 =
    | Foo of Foo8131
    | Bar

[<RequireQualifiedAccess>]
module Foo8132 =
    let foo: Foo8132 = Foo8132.Foo Foo8131.foo

    let tryGetFoo (foo: Foo8132) : Foo8131 option =
        match foo with
        | Foo8132.Foo foo -> Some foo
        | Foo8132.Bar -> None
