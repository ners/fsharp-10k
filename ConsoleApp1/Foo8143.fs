namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8143 =
    | Foo of Foo8142
    | Bar

[<RequireQualifiedAccess>]
module Foo8143 =
    let foo: Foo8143 = Foo8143.Foo Foo8142.foo

    let tryGetFoo (foo: Foo8143) : Foo8142 option =
        match foo with
        | Foo8143.Foo foo -> Some foo
        | Foo8143.Bar -> None
