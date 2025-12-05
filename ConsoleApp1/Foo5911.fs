namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5911 =
    | Foo of Foo5910
    | Bar

[<RequireQualifiedAccess>]
module Foo5911 =
    let foo: Foo5911 = Foo5911.Foo Foo5910.foo

    let tryGetFoo (foo: Foo5911) : Foo5910 option =
        match foo with
        | Foo5911.Foo foo -> Some foo
        | Foo5911.Bar -> None
