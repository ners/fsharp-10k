namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8318 =
    | Foo of Foo8317
    | Bar

[<RequireQualifiedAccess>]
module Foo8318 =
    let foo: Foo8318 = Foo8318.Foo Foo8317.foo

    let tryGetFoo (foo: Foo8318) : Foo8317 option =
        match foo with
        | Foo8318.Foo foo -> Some foo
        | Foo8318.Bar -> None
