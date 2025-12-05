namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8168 =
    | Foo of Foo8167
    | Bar

[<RequireQualifiedAccess>]
module Foo8168 =
    let foo: Foo8168 = Foo8168.Foo Foo8167.foo

    let tryGetFoo (foo: Foo8168) : Foo8167 option =
        match foo with
        | Foo8168.Foo foo -> Some foo
        | Foo8168.Bar -> None
