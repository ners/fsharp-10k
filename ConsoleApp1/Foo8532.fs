namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8532 =
    | Foo of Foo8531
    | Bar

[<RequireQualifiedAccess>]
module Foo8532 =
    let foo: Foo8532 = Foo8532.Foo Foo8531.foo

    let tryGetFoo (foo: Foo8532) : Foo8531 option =
        match foo with
        | Foo8532.Foo foo -> Some foo
        | Foo8532.Bar -> None
