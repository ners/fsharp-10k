namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo827 =
    | Foo of Foo826
    | Bar

[<RequireQualifiedAccess>]
module Foo827 =
    let foo: Foo827 = Foo827.Foo Foo826.foo

    let tryGetFoo (foo: Foo827) : Foo826 option =
        match foo with
        | Foo827.Foo foo -> Some foo
        | Foo827.Bar -> None
