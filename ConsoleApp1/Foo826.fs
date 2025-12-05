namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo826 =
    | Foo of Foo825
    | Bar

[<RequireQualifiedAccess>]
module Foo826 =
    let foo: Foo826 = Foo826.Foo Foo825.foo

    let tryGetFoo (foo: Foo826) : Foo825 option =
        match foo with
        | Foo826.Foo foo -> Some foo
        | Foo826.Bar -> None
