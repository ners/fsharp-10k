namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5855 =
    | Foo of Foo5854
    | Bar

[<RequireQualifiedAccess>]
module Foo5855 =
    let foo: Foo5855 = Foo5855.Foo Foo5854.foo

    let tryGetFoo (foo: Foo5855) : Foo5854 option =
        match foo with
        | Foo5855.Foo foo -> Some foo
        | Foo5855.Bar -> None
