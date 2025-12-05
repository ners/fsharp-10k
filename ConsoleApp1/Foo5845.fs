namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5845 =
    | Foo of Foo5844
    | Bar

[<RequireQualifiedAccess>]
module Foo5845 =
    let foo: Foo5845 = Foo5845.Foo Foo5844.foo

    let tryGetFoo (foo: Foo5845) : Foo5844 option =
        match foo with
        | Foo5845.Foo foo -> Some foo
        | Foo5845.Bar -> None
