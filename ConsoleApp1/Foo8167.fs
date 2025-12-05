namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8167 =
    | Foo of Foo8166
    | Bar

[<RequireQualifiedAccess>]
module Foo8167 =
    let foo: Foo8167 = Foo8167.Foo Foo8166.foo

    let tryGetFoo (foo: Foo8167) : Foo8166 option =
        match foo with
        | Foo8167.Foo foo -> Some foo
        | Foo8167.Bar -> None
