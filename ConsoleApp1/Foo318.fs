namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo318 =
    | Foo of Foo317
    | Bar

[<RequireQualifiedAccess>]
module Foo318 =
    let foo: Foo318 = Foo318.Foo Foo317.foo

    let tryGetFoo (foo: Foo318) : Foo317 option =
        match foo with
        | Foo318.Foo foo -> Some foo
        | Foo318.Bar -> None
