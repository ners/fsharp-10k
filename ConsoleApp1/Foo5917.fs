namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5917 =
    | Foo of Foo5916
    | Bar

[<RequireQualifiedAccess>]
module Foo5917 =
    let foo: Foo5917 = Foo5917.Foo Foo5916.foo

    let tryGetFoo (foo: Foo5917) : Foo5916 option =
        match foo with
        | Foo5917.Foo foo -> Some foo
        | Foo5917.Bar -> None
