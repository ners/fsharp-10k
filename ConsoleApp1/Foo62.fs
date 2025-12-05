namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo62 =
    | Foo of Foo61
    | Bar

[<RequireQualifiedAccess>]
module Foo62 =
    let foo: Foo62 = Foo62.Foo Foo61.foo

    let tryGetFoo (foo: Foo62) : Foo61 option =
        match foo with
        | Foo62.Foo foo -> Some foo
        | Foo62.Bar -> None
