namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5913 =
    | Foo of Foo5912
    | Bar

[<RequireQualifiedAccess>]
module Foo5913 =
    let foo: Foo5913 = Foo5913.Foo Foo5912.foo

    let tryGetFoo (foo: Foo5913) : Foo5912 option =
        match foo with
        | Foo5913.Foo foo -> Some foo
        | Foo5913.Bar -> None
