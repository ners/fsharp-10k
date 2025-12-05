namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5307 =
    | Foo of Foo5306
    | Bar

[<RequireQualifiedAccess>]
module Foo5307 =
    let foo: Foo5307 = Foo5307.Foo Foo5306.foo

    let tryGetFoo (foo: Foo5307) : Foo5306 option =
        match foo with
        | Foo5307.Foo foo -> Some foo
        | Foo5307.Bar -> None
