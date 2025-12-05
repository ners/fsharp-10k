namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8842 =
    | Foo of Foo8841
    | Bar

[<RequireQualifiedAccess>]
module Foo8842 =
    let foo: Foo8842 = Foo8842.Foo Foo8841.foo

    let tryGetFoo (foo: Foo8842) : Foo8841 option =
        match foo with
        | Foo8842.Foo foo -> Some foo
        | Foo8842.Bar -> None
