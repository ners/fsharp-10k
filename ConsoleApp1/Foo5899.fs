namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5899 =
    | Foo of Foo5898
    | Bar

[<RequireQualifiedAccess>]
module Foo5899 =
    let foo: Foo5899 = Foo5899.Foo Foo5898.foo

    let tryGetFoo (foo: Foo5899) : Foo5898 option =
        match foo with
        | Foo5899.Foo foo -> Some foo
        | Foo5899.Bar -> None
