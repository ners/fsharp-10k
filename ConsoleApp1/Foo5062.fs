namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5062 =
    | Foo of Foo5061
    | Bar

[<RequireQualifiedAccess>]
module Foo5062 =
    let foo: Foo5062 = Foo5062.Foo Foo5061.foo

    let tryGetFoo (foo: Foo5062) : Foo5061 option =
        match foo with
        | Foo5062.Foo foo -> Some foo
        | Foo5062.Bar -> None
