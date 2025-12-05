namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4918 =
    | Foo of Foo4917
    | Bar

[<RequireQualifiedAccess>]
module Foo4918 =
    let foo: Foo4918 = Foo4918.Foo Foo4917.foo

    let tryGetFoo (foo: Foo4918) : Foo4917 option =
        match foo with
        | Foo4918.Foo foo -> Some foo
        | Foo4918.Bar -> None
