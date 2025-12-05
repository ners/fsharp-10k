namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8144 =
    | Foo of Foo8143
    | Bar

[<RequireQualifiedAccess>]
module Foo8144 =
    let foo: Foo8144 = Foo8144.Foo Foo8143.foo

    let tryGetFoo (foo: Foo8144) : Foo8143 option =
        match foo with
        | Foo8144.Foo foo -> Some foo
        | Foo8144.Bar -> None
