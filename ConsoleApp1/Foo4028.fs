namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4028 =
    | Foo of Foo4027
    | Bar

[<RequireQualifiedAccess>]
module Foo4028 =
    let foo: Foo4028 = Foo4028.Foo Foo4027.foo

    let tryGetFoo (foo: Foo4028) : Foo4027 option =
        match foo with
        | Foo4028.Foo foo -> Some foo
        | Foo4028.Bar -> None
