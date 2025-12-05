namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8533 =
    | Foo of Foo8532
    | Bar

[<RequireQualifiedAccess>]
module Foo8533 =
    let foo: Foo8533 = Foo8533.Foo Foo8532.foo

    let tryGetFoo (foo: Foo8533) : Foo8532 option =
        match foo with
        | Foo8533.Foo foo -> Some foo
        | Foo8533.Bar -> None
