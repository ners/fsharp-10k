namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5954 =
    | Foo of Foo5953
    | Bar

[<RequireQualifiedAccess>]
module Foo5954 =
    let foo: Foo5954 = Foo5954.Foo Foo5953.foo

    let tryGetFoo (foo: Foo5954) : Foo5953 option =
        match foo with
        | Foo5954.Foo foo -> Some foo
        | Foo5954.Bar -> None
