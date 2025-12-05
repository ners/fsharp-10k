namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5828 =
    | Foo of Foo5827
    | Bar

[<RequireQualifiedAccess>]
module Foo5828 =
    let foo: Foo5828 = Foo5828.Foo Foo5827.foo

    let tryGetFoo (foo: Foo5828) : Foo5827 option =
        match foo with
        | Foo5828.Foo foo -> Some foo
        | Foo5828.Bar -> None
