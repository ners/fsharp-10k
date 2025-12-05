namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5960 =
    | Foo of Foo5959
    | Bar

[<RequireQualifiedAccess>]
module Foo5960 =
    let foo: Foo5960 = Foo5960.Foo Foo5959.foo

    let tryGetFoo (foo: Foo5960) : Foo5959 option =
        match foo with
        | Foo5960.Foo foo -> Some foo
        | Foo5960.Bar -> None
