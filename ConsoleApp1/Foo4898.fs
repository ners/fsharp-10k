namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4898 =
    | Foo of Foo4897
    | Bar

[<RequireQualifiedAccess>]
module Foo4898 =
    let foo: Foo4898 = Foo4898.Foo Foo4897.foo

    let tryGetFoo (foo: Foo4898) : Foo4897 option =
        match foo with
        | Foo4898.Foo foo -> Some foo
        | Foo4898.Bar -> None
