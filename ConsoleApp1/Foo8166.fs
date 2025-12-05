namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8166 =
    | Foo of Foo8165
    | Bar

[<RequireQualifiedAccess>]
module Foo8166 =
    let foo: Foo8166 = Foo8166.Foo Foo8165.foo

    let tryGetFoo (foo: Foo8166) : Foo8165 option =
        match foo with
        | Foo8166.Foo foo -> Some foo
        | Foo8166.Bar -> None
