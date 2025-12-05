namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5918 =
    | Foo of Foo5917
    | Bar

[<RequireQualifiedAccess>]
module Foo5918 =
    let foo: Foo5918 = Foo5918.Foo Foo5917.foo

    let tryGetFoo (foo: Foo5918) : Foo5917 option =
        match foo with
        | Foo5918.Foo foo -> Some foo
        | Foo5918.Bar -> None
