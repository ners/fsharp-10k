namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5922 =
    | Foo of Foo5921
    | Bar

[<RequireQualifiedAccess>]
module Foo5922 =
    let foo: Foo5922 = Foo5922.Foo Foo5921.foo

    let tryGetFoo (foo: Foo5922) : Foo5921 option =
        match foo with
        | Foo5922.Foo foo -> Some foo
        | Foo5922.Bar -> None
