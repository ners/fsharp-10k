namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8467 =
    | Foo of Foo8466
    | Bar

[<RequireQualifiedAccess>]
module Foo8467 =
    let foo: Foo8467 = Foo8467.Foo Foo8466.foo

    let tryGetFoo (foo: Foo8467) : Foo8466 option =
        match foo with
        | Foo8467.Foo foo -> Some foo
        | Foo8467.Bar -> None
