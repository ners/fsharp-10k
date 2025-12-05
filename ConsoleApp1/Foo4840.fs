namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4840 =
    | Foo of Foo4839
    | Bar

[<RequireQualifiedAccess>]
module Foo4840 =
    let foo: Foo4840 = Foo4840.Foo Foo4839.foo

    let tryGetFoo (foo: Foo4840) : Foo4839 option =
        match foo with
        | Foo4840.Foo foo -> Some foo
        | Foo4840.Bar -> None
