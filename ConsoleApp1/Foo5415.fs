namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5415 =
    | Foo of Foo5414
    | Bar

[<RequireQualifiedAccess>]
module Foo5415 =
    let foo: Foo5415 = Foo5415.Foo Foo5414.foo

    let tryGetFoo (foo: Foo5415) : Foo5414 option =
        match foo with
        | Foo5415.Foo foo -> Some foo
        | Foo5415.Bar -> None
