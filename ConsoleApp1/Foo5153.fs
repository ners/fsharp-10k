namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5153 =
    | Foo of Foo5152
    | Bar

[<RequireQualifiedAccess>]
module Foo5153 =
    let foo: Foo5153 = Foo5153.Foo Foo5152.foo

    let tryGetFoo (foo: Foo5153) : Foo5152 option =
        match foo with
        | Foo5153.Foo foo -> Some foo
        | Foo5153.Bar -> None
