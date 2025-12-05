namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5949 =
    | Foo of Foo5948
    | Bar

[<RequireQualifiedAccess>]
module Foo5949 =
    let foo: Foo5949 = Foo5949.Foo Foo5948.foo

    let tryGetFoo (foo: Foo5949) : Foo5948 option =
        match foo with
        | Foo5949.Foo foo -> Some foo
        | Foo5949.Bar -> None
