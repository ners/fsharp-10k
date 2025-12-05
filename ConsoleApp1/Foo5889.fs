namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5889 =
    | Foo of Foo5888
    | Bar

[<RequireQualifiedAccess>]
module Foo5889 =
    let foo: Foo5889 = Foo5889.Foo Foo5888.foo

    let tryGetFoo (foo: Foo5889) : Foo5888 option =
        match foo with
        | Foo5889.Foo foo -> Some foo
        | Foo5889.Bar -> None
