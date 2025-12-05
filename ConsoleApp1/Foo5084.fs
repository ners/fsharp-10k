namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5084 =
    | Foo of Foo5083
    | Bar

[<RequireQualifiedAccess>]
module Foo5084 =
    let foo: Foo5084 = Foo5084.Foo Foo5083.foo

    let tryGetFoo (foo: Foo5084) : Foo5083 option =
        match foo with
        | Foo5084.Foo foo -> Some foo
        | Foo5084.Bar -> None
