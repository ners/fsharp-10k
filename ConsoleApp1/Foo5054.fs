namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5054 =
    | Foo of Foo5053
    | Bar

[<RequireQualifiedAccess>]
module Foo5054 =
    let foo: Foo5054 = Foo5054.Foo Foo5053.foo

    let tryGetFoo (foo: Foo5054) : Foo5053 option =
        match foo with
        | Foo5054.Foo foo -> Some foo
        | Foo5054.Bar -> None
