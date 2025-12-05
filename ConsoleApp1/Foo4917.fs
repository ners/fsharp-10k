namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4917 =
    | Foo of Foo4916
    | Bar

[<RequireQualifiedAccess>]
module Foo4917 =
    let foo: Foo4917 = Foo4917.Foo Foo4916.foo

    let tryGetFoo (foo: Foo4917) : Foo4916 option =
        match foo with
        | Foo4917.Foo foo -> Some foo
        | Foo4917.Bar -> None
